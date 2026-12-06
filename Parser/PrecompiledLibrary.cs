using System;
using System.Collections.Generic;

namespace Phonix.Parse
{
    // The standard library (the embedded Resx/std.* files), precompiled.
    //
    // Parsing the std files is a large part of a short run: phonix is often
    // run many times on a few words, and every run imports std.features and
    // a std.symbols file. So the declarations in those files are recorded, as
    // written, in PrecompiledLibrary.Generated.cs, and importing one replays
    // its declarations instead of lexing and parsing the text (~8 ms -> <1 ms
    // per run).
    //
    // Replaying a declaration does what PhonologyBuilder does for it once
    // it's parsed, with the same calls: features are made by Util.MakeFeature,
    // symbol matrices look their features up by name in the Phonology as it
    // is at that point (which the importing file may have changed), and
    // errors are reported, by ErrorReporter, as they would be by the builder.
    // So an import behaves the same either way: the same Phonology, events,
    // warnings and errors. Only the std files' constructs are supported:
    // features, and symbols whose matrices are binary feature values.
    //
    // The generated file is checked in, and a unit test
    // (Test/PrecompiledLibrary.cs) regenerates it from Resx/ and fails if it's
    // out of date: after changing a std file, run `make stdlib`. The test also
    // checks that importing each file gives the same results either way.
    //
    // PhonixParser.ParseImport uses this for an import that resolves to an
    // embedded resource, except with --dump-json or --check, which describe
    // each declaration from its parse tree, and so parse the text.
    internal static partial class PrecompiledLibrary
    {
        // Tests turn this off to compare against parsing the text
        internal static bool Enabled = true;

        // The declarations of a std file, or null if it isn't precompiled
        public static Declaration[] Find(string file)
        {
            return Enabled ? Declarations(file) : null;
        }

        // Adds a precompiled file's declarations to the Phonology. As when
        // parsing, errors are printed as they're found, and then a
        // ParseException is thrown at the end of the file.
        public static void Load(string file, Declaration[] declarations, Phonology phono)
        {
            var errors = new ErrorReporter(file);
            foreach (var decl in declarations)
            {
                decl.Declare(phono, errors);
            }
            if (errors.HasErrors)
            {
                throw new ParseException(file);
            }
        }

        // A declaration as written on one line of a std file
        internal abstract class Declaration
        {
            public readonly int Line;
            public readonly string Name;
            public readonly (string Label, string Value)[] Params;

            protected Declaration(int line, string name, (string, string)[] plist)
            {
                Line = line;
                Name = name;
                Params = plist;
            }

            public abstract void Declare(Phonology phono, ErrorReporter errors);

            // A new list each time, as Util.MakeFeature changes it. As when
            // parsing, a parameter given twice is fatal (an ArgumentException).
            protected ParamList MakeParamList()
            {
                if (Params == null)
                {
                    return null;
                }
                var paramList = new ParamList();
                foreach (var (label, value) in Params)
                {
                    paramList.Add(label, value);
                }
                return paramList;
            }

            // As PhonologyBuilder.Run: a PhonixException is reported, and the
            // declaration is skipped
            protected bool Run(ErrorReporter errors, Action action)
            {
                try
                {
                    action();
                    return true;
                }
                catch (PhonixException ex)
                {
                    errors.Report(Line, ex.Message);
                    return false;
                }
            }
        }

        // feature <name> (<params>)
        internal sealed class FeatureDeclaration : Declaration
        {
            public FeatureDeclaration(int line, string name, (string, string)[] plist)
                : base(line, name, plist)
            {
            }

            public override void Declare(Phonology phono, ErrorReporter errors)
            {
                var plist = MakeParamList();
                Run(errors, () => phono.FeatureSet.Add(Util.MakeFeature(Name, plist, phono)));
            }
        }

        // symbol <name> (<params>) [+feature -feature ...]
        internal sealed class SymbolDeclaration : Declaration
        {
            // each a sign and a binary feature's name, e.g. "+cons"
            public readonly string[] Values;

            public SymbolDeclaration(int line, string name, (string, string)[] plist, string[] values)
                : base(line, name, plist)
            {
                Values = values;
            }

            public override void Declare(Phonology phono, ErrorReporter errors)
            {
                // the parameters come before the matrix
                var plist = MakeParamList();

                // each value that can't be resolved is an error, and then the
                // symbol isn't declared
                var values = new List<object>(Values.Length);
                bool resolved = true;
                foreach (var value in Values)
                {
                    resolved &= Run(errors, () =>
                    {
                        var feature = phono.FeatureSet.Get<BinaryFeature>(value[1..]);
                        values.Add(value[0] == '+' ? feature.PlusValue : feature.MinusValue);
                    });
                }
                if (resolved)
                {
                    Run(errors, () => Util.MakeAndAddSymbol(Name, SemanticContext.FeatureMatrix(values), plist, phono.SymbolSet));
                }
            }
        }

        // for the generated file
        private static FeatureDeclaration Feature(int line, string name, (string, string)[] plist)
        {
            return new FeatureDeclaration(line, name, plist);
        }

        private static SymbolDeclaration Symbol(int line, string name, (string, string)[] plist, string[] values)
        {
            return new SymbolDeclaration(line, name, plist, values);
        }
    }
}
