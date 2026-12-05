// $ANTLR 3.1.3 Mar 18, 2009 10:09:25 Parser/Phonix.g

// The variable 'variable' is assigned but its value is never used.
#pragma warning disable 168, 219
// Unreachable code detected.
#pragma warning disable 162


    using Phonix;
    using System.Collections.Generic;
    using System.Linq;


using System;
using Antlr.Runtime;
using IList 		= System.Collections.IList;
using ArrayList 	= System.Collections.ArrayList;
using Stack 		= Antlr.Runtime.Collections.StackList;


namespace  Phonix.Parse 
{
public partial class PhonixParser : Parser
{
    public static readonly string[] tokenNames = new string[] 
	{
        "<invalid>", 
		"<EOR>", 
		"<DOWN>", 
		"<UP>", 
		"PLUS", 
		"MINUS", 
		"NULL", 
		"EQ", 
		"LBRACE", 
		"RBRACE", 
		"LPAREN", 
		"RPAREN", 
		"LANGLE", 
		"RANGLE", 
		"IMPORT", 
		"FEATURE", 
		"SYMBOL", 
		"RULE", 
		"SYLLABLE", 
		"ONSET", 
		"NUCLEUS", 
		"CODA", 
		"SLASH", 
		"POUND", 
		"ARROW", 
		"UNDERSCORE", 
		"BOUNDARY", 
		"DIGIT", 
		"ALPHA", 
		"SPACE", 
		"EOL", 
		"RESERVED_START", 
		"RESERVED_MID", 
		"CHAR_START", 
		"CHAR_MID", 
		"SQ", 
		"DQ", 
		"NUMBER", 
		"LABEL", 
		"STR", 
		"QSTR", 
		"COMMENT", 
		"WS"
    };

    public const int UNDERSCORE = 25;
    public const int RANGLE = 13;
    public const int QSTR = 40;
    public const int SYLLABLE = 18;
    public const int ALPHA = 28;
    public const int DQ = 36;
    public const int COMMENT = 41;
    public const int MINUS = 5;
    public const int LANGLE = 12;
    public const int SPACE = 29;
    public const int STR = 39;
    public const int IMPORT = 14;
    public const int ARROW = 24;
    public const int LABEL = 38;
    public const int RULE = 17;
    public const int WS = 42;
    public const int EOF = -1;
    public const int SQ = 35;
    public const int POUND = 23;
    public const int CHAR_START = 33;
    public const int RESERVED_START = 31;
    public const int NUMBER = 37;
    public const int NULL = 6;
    public const int EOL = 30;
    public const int LPAREN = 10;
    public const int SLASH = 22;
    public const int RPAREN = 11;
    public const int EQ = 7;
    public const int DIGIT = 27;
    public const int RBRACE = 9;
    public const int SYMBOL = 16;
    public const int CHAR_MID = 34;
    public const int NUCLEUS = 20;
    public const int CODA = 21;
    public const int FEATURE = 15;
    public const int BOUNDARY = 26;
    public const int ONSET = 19;
    public const int PLUS = 4;
    public const int LBRACE = 8;
    public const int RESERVED_MID = 32;

    // delegates
    // delegators



        public PhonixParser(ITokenStream input)
    		: this(input, new RecognizerSharedState()) {
        }

        public PhonixParser(ITokenStream input, RecognizerSharedState state)
    		: base(input, state) {
            InitializeCyclicDFAs();

             
        }
        

    override public string[] TokenNames {
		get { return PhonixParser.tokenNames; }
    }

    override public string GrammarFileName {
		get { return "Parser/Phonix.g"; }
    }



    // $ANTLR start "str"
    // Parser/Phonix.g:116:1: str returns [string val] : ( STR | QSTR | LABEL | NUMBER );
    public string str() // throws RecognitionException [1]
    {   
        string val = default(string);

        IToken STR1 = null;
        IToken QSTR2 = null;
        IToken LABEL3 = null;
        IToken NUMBER4 = null;

        try 
    	{
            // Parser/Phonix.g:116:25: ( STR | QSTR | LABEL | NUMBER )
            int alt1 = 4;
            switch ( input.LA(1) ) 
            {
            case STR:
            	{
                alt1 = 1;
                }
                break;
            case QSTR:
            	{
                alt1 = 2;
                }
                break;
            case LABEL:
            	{
                alt1 = 3;
                }
                break;
            case NUMBER:
            	{
                alt1 = 4;
                }
                break;
            	default:
            	    NoViableAltException nvae_d1s0 =
            	        new NoViableAltException("", 1, 0, input);

            	    throw nvae_d1s0;
            }

            switch (alt1) 
            {
                case 1 :
                    // Parser/Phonix.g:117:9: STR
                    {
                    	STR1=(IToken)Match(input,STR,FOLLOW_STR_in_str658); 
                    	 val =  ((STR1 != null) ? STR1.Text : null); 

                    }
                    break;
                case 2 :
                    // Parser/Phonix.g:118:9: QSTR
                    {
                    	QSTR2=(IToken)Match(input,QSTR,FOLLOW_QSTR_in_str670); 
                    	 val =  ((QSTR2 != null) ? QSTR2.Text : null).Substring(1, ((QSTR2 != null) ? QSTR2.Text : null).Length - 2); 

                    }
                    break;
                case 3 :
                    // Parser/Phonix.g:119:9: LABEL
                    {
                    	LABEL3=(IToken)Match(input,LABEL,FOLLOW_LABEL_in_str682); 
                    	 val =  ((LABEL3 != null) ? LABEL3.Text : null); 

                    }
                    break;
                case 4 :
                    // Parser/Phonix.g:120:9: NUMBER
                    {
                    	NUMBER4=(IToken)Match(input,NUMBER,FOLLOW_NUMBER_in_str694); 
                    	 val =  ((NUMBER4 != null) ? NUMBER4.Text : null); 

                    }
                    break;

            }
        }

        catch (RecognitionException re) 
        {
            _parseError = true;
            Console.Error.WriteLine(String.Format(
                "{0} line {1}: Unexpected {2}",
                _currentFile, 
                re.Line,
                GetTokenErrorDisplay(re.Token))
            );
            Recover(input,re);
        }
        catch (ParseException parseEx)
        {
            // parse exceptions should propagate from their original source
            throw;
        }
        catch (PhonixException px)
        {
            IToken token = input.LT(-1);
            Console.Error.WriteLine(String.Format("{0} line {1}: {2}", _currentFile, token.Line, px.Message));
            _parseError = true;
        }
        catch (ArgumentNullException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        catch (NullReferenceException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        finally 
    	{
        }
        return val;
    }
    // $ANTLR end "str"


    // $ANTLR start "label"
    // Parser/Phonix.g:123:1: label returns [string val] : ( LABEL | NUMBER );
    public string label() // throws RecognitionException [1]
    {   
        string val = default(string);

        IToken LABEL5 = null;
        IToken NUMBER6 = null;

        try 
    	{
            // Parser/Phonix.g:123:27: ( LABEL | NUMBER )
            int alt2 = 2;
            int LA2_0 = input.LA(1);

            if ( (LA2_0 == LABEL) )
            {
                alt2 = 1;
            }
            else if ( (LA2_0 == NUMBER) )
            {
                alt2 = 2;
            }
            else 
            {
                NoViableAltException nvae_d2s0 =
                    new NoViableAltException("", 2, 0, input);

                throw nvae_d2s0;
            }
            switch (alt2) 
            {
                case 1 :
                    // Parser/Phonix.g:124:9: LABEL
                    {
                    	LABEL5=(IToken)Match(input,LABEL,FOLLOW_LABEL_in_label720); 
                    	 val =  ((LABEL5 != null) ? LABEL5.Text : null); 

                    }
                    break;
                case 2 :
                    // Parser/Phonix.g:125:9: NUMBER
                    {
                    	NUMBER6=(IToken)Match(input,NUMBER,FOLLOW_NUMBER_in_label732); 
                    	 val =  ((NUMBER6 != null) ? NUMBER6.Text : null); 

                    }
                    break;

            }
        }

        catch (RecognitionException re) 
        {
            _parseError = true;
            Console.Error.WriteLine(String.Format(
                "{0} line {1}: Unexpected {2}",
                _currentFile, 
                re.Line,
                GetTokenErrorDisplay(re.Token))
            );
            Recover(input,re);
        }
        catch (ParseException parseEx)
        {
            // parse exceptions should propagate from their original source
            throw;
        }
        catch (PhonixException px)
        {
            IToken token = input.LT(-1);
            Console.Error.WriteLine(String.Format("{0} line {1}: {2}", _currentFile, token.Line, px.Message));
            _parseError = true;
        }
        catch (ArgumentNullException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        catch (NullReferenceException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        finally 
    	{
        }
        return val;
    }
    // $ANTLR end "label"


    // $ANTLR start "parseRoot"
    // Parser/Phonix.g:130:1: parseRoot : ( phonixDecl )* EOF ;
    public void parseRoot() // throws RecognitionException [1]
    {   
        try 
    	{
            // Parser/Phonix.g:130:10: ( ( phonixDecl )* EOF )
            // Parser/Phonix.g:131:5: ( phonixDecl )* EOF
            {
            	// Parser/Phonix.g:131:5: ( phonixDecl )*
            	do 
            	{
            	    int alt3 = 2;
            	    int LA3_0 = input.LA(1);

            	    if ( ((LA3_0 >= IMPORT && LA3_0 <= SYLLABLE)) )
            	    {
            	        alt3 = 1;
            	    }


            	    switch (alt3) 
            		{
            			case 1 :
            			    // Parser/Phonix.g:131:5: phonixDecl
            			    {
            			    	PushFollow(FOLLOW_phonixDecl_in_parseRoot753);
            			    	phonixDecl();
            			    	state.followingStackPointer--;


            			    }
            			    break;

            			default:
            			    goto loop3;
            	    }
            	} while (true);

            	loop3:
            		;	// Stops C# compiler whining that label 'loop3' has no statements

            	Match(input,EOF,FOLLOW_EOF_in_parseRoot756); 

            }

        }

        catch (RecognitionException re) 
        {
            _parseError = true;
            Console.Error.WriteLine(String.Format(
                "{0} line {1}: Unexpected {2}",
                _currentFile, 
                re.Line,
                GetTokenErrorDisplay(re.Token))
            );
            Recover(input,re);
        }
        catch (ParseException parseEx)
        {
            // parse exceptions should propagate from their original source
            throw;
        }
        catch (PhonixException px)
        {
            IToken token = input.LT(-1);
            Console.Error.WriteLine(String.Format("{0} line {1}: {2}", _currentFile, token.Line, px.Message));
            _parseError = true;
        }
        catch (ArgumentNullException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        catch (NullReferenceException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        finally 
    	{
        }
        return ;
    }
    // $ANTLR end "parseRoot"


    // $ANTLR start "phonixDecl"
    // Parser/Phonix.g:134:1: phonixDecl : ( importDecl | featureDecl | featureValueGroupDecl | symbolDecl | ruleDecl | syllableDecl );
    public void phonixDecl() // throws RecognitionException [1]
    {   
        Feature featureDecl7 = default(Feature);


        try 
    	{
            // Parser/Phonix.g:134:11: ( importDecl | featureDecl | featureValueGroupDecl | symbolDecl | ruleDecl | syllableDecl )
            int alt4 = 6;
            switch ( input.LA(1) ) 
            {
            case IMPORT:
            	{
                alt4 = 1;
                }
                break;
            case FEATURE:
            	{
                int LA4_2 = input.LA(2);

                if ( (LA4_2 == LBRACE) )
                {
                    alt4 = 3;
                }
                else if ( ((LA4_2 >= NUMBER && LA4_2 <= QSTR)) )
                {
                    alt4 = 2;
                }
                else 
                {
                    NoViableAltException nvae_d4s2 =
                        new NoViableAltException("", 4, 2, input);

                    throw nvae_d4s2;
                }
                }
                break;
            case SYMBOL:
            	{
                alt4 = 4;
                }
                break;
            case RULE:
            	{
                alt4 = 5;
                }
                break;
            case SYLLABLE:
            	{
                alt4 = 6;
                }
                break;
            	default:
            	    NoViableAltException nvae_d4s0 =
            	        new NoViableAltException("", 4, 0, input);

            	    throw nvae_d4s0;
            }

            switch (alt4) 
            {
                case 1 :
                    // Parser/Phonix.g:135:9: importDecl
                    {
                    	PushFollow(FOLLOW_importDecl_in_phonixDecl776);
                    	importDecl();
                    	state.followingStackPointer--;


                    }
                    break;
                case 2 :
                    // Parser/Phonix.g:136:9: featureDecl
                    {
                    	PushFollow(FOLLOW_featureDecl_in_phonixDecl786);
                    	featureDecl7 = featureDecl();
                    	state.followingStackPointer--;

                    	 _phono.FeatureSet.Add(featureDecl7); 

                    }
                    break;
                case 3 :
                    // Parser/Phonix.g:137:9: featureValueGroupDecl
                    {
                    	PushFollow(FOLLOW_featureValueGroupDecl_in_phonixDecl798);
                    	featureValueGroupDecl();
                    	state.followingStackPointer--;


                    }
                    break;
                case 4 :
                    // Parser/Phonix.g:138:9: symbolDecl
                    {
                    	PushFollow(FOLLOW_symbolDecl_in_phonixDecl808);
                    	symbolDecl();
                    	state.followingStackPointer--;


                    }
                    break;
                case 5 :
                    // Parser/Phonix.g:139:9: ruleDecl
                    {
                    	PushFollow(FOLLOW_ruleDecl_in_phonixDecl820);
                    	ruleDecl();
                    	state.followingStackPointer--;


                    }
                    break;
                case 6 :
                    // Parser/Phonix.g:140:9: syllableDecl
                    {
                    	PushFollow(FOLLOW_syllableDecl_in_phonixDecl832);
                    	syllableDecl();
                    	state.followingStackPointer--;


                    }
                    break;

            }
        }

        catch (RecognitionException re) 
        {
            _parseError = true;
            Console.Error.WriteLine(String.Format(
                "{0} line {1}: Unexpected {2}",
                _currentFile, 
                re.Line,
                GetTokenErrorDisplay(re.Token))
            );
            Recover(input,re);
        }
        catch (ParseException parseEx)
        {
            // parse exceptions should propagate from their original source
            throw;
        }
        catch (PhonixException px)
        {
            IToken token = input.LT(-1);
            Console.Error.WriteLine(String.Format("{0} line {1}: {2}", _currentFile, token.Line, px.Message));
            _parseError = true;
        }
        catch (ArgumentNullException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        catch (NullReferenceException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        finally 
    	{
        }
        return ;
    }
    // $ANTLR end "phonixDecl"


    // $ANTLR start "importDecl"
    // Parser/Phonix.g:145:1: importDecl : IMPORT str ;
    public void importDecl() // throws RecognitionException [1]
    {   
        string str8 = default(string);


        try 
    	{
            // Parser/Phonix.g:145:11: ( IMPORT str )
            // Parser/Phonix.g:146:5: IMPORT str
            {
            	Match(input,IMPORT,FOLLOW_IMPORT_in_importDecl851); 
            	PushFollow(FOLLOW_str_in_importDecl853);
            	str8 = str();
            	state.followingStackPointer--;

            	 ParseImport(str8); 

            }

        }

        catch (RecognitionException re) 
        {
            _parseError = true;
            Console.Error.WriteLine(String.Format(
                "{0} line {1}: Unexpected {2}",
                _currentFile, 
                re.Line,
                GetTokenErrorDisplay(re.Token))
            );
            Recover(input,re);
        }
        catch (ParseException parseEx)
        {
            // parse exceptions should propagate from their original source
            throw;
        }
        catch (PhonixException px)
        {
            IToken token = input.LT(-1);
            Console.Error.WriteLine(String.Format("{0} line {1}: {2}", _currentFile, token.Line, px.Message));
            _parseError = true;
        }
        catch (ArgumentNullException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        catch (NullReferenceException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        finally 
    	{
        }
        return ;
    }
    // $ANTLR end "importDecl"


    // $ANTLR start "featureDecl"
    // Parser/Phonix.g:152:1: featureDecl returns [Feature val] : FEATURE str ( paramList )? ;
    public Feature featureDecl() // throws RecognitionException [1]
    {   
        Feature val = default(Feature);

        string str9 = default(string);

        ParamList paramList10 = default(ParamList);


        try 
    	{
            // Parser/Phonix.g:152:34: ( FEATURE str ( paramList )? )
            // Parser/Phonix.g:153:5: FEATURE str ( paramList )?
            {
            	Match(input,FEATURE,FOLLOW_FEATURE_in_featureDecl883); 
            	PushFollow(FOLLOW_str_in_featureDecl885);
            	str9 = str();
            	state.followingStackPointer--;

            	// Parser/Phonix.g:153:17: ( paramList )?
            	int alt5 = 2;
            	int LA5_0 = input.LA(1);

            	if ( (LA5_0 == LPAREN) )
            	{
            	    alt5 = 1;
            	}
            	switch (alt5) 
            	{
            	    case 1 :
            	        // Parser/Phonix.g:153:17: paramList
            	        {
            	        	PushFollow(FOLLOW_paramList_in_featureDecl887);
            	        	paramList10 = paramList();
            	        	state.followingStackPointer--;


            	        }
            	        break;

            	}

            	 val =  Util.MakeFeature(str9, paramList10, _phono); 

            }

        }

        catch (RecognitionException re) 
        {
            _parseError = true;
            Console.Error.WriteLine(String.Format(
                "{0} line {1}: Unexpected {2}",
                _currentFile, 
                re.Line,
                GetTokenErrorDisplay(re.Token))
            );
            Recover(input,re);
        }
        catch (ParseException parseEx)
        {
            // parse exceptions should propagate from their original source
            throw;
        }
        catch (PhonixException px)
        {
            IToken token = input.LT(-1);
            Console.Error.WriteLine(String.Format("{0} line {1}: {2}", _currentFile, token.Line, px.Message));
            _parseError = true;
        }
        catch (ArgumentNullException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        catch (NullReferenceException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        finally 
    	{
        }
        return val;
    }
    // $ANTLR end "featureDecl"


    // $ANTLR start "feature"
    // Parser/Phonix.g:157:1: feature returns [Feature val] : str ;
    public Feature feature() // throws RecognitionException [1]
    {   
        Feature val = default(Feature);

        string str11 = default(string);


        try 
    	{
            // Parser/Phonix.g:157:30: ( str )
            // Parser/Phonix.g:158:5: str
            {
            	PushFollow(FOLLOW_str_in_feature914);
            	str11 = str();
            	state.followingStackPointer--;

            	 val =  _phono.FeatureSet.Get<Feature>(str11); 

            }

        }

        catch (RecognitionException re) 
        {
            _parseError = true;
            Console.Error.WriteLine(String.Format(
                "{0} line {1}: Unexpected {2}",
                _currentFile, 
                re.Line,
                GetTokenErrorDisplay(re.Token))
            );
            Recover(input,re);
        }
        catch (ParseException parseEx)
        {
            // parse exceptions should propagate from their original source
            throw;
        }
        catch (PhonixException px)
        {
            IToken token = input.LT(-1);
            Console.Error.WriteLine(String.Format("{0} line {1}: {2}", _currentFile, token.Line, px.Message));
            _parseError = true;
        }
        catch (ArgumentNullException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        catch (NullReferenceException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        finally 
    	{
        }
        return val;
    }
    // $ANTLR end "feature"


    // $ANTLR start "unaryFeature"
    // Parser/Phonix.g:162:1: unaryFeature returns [UnaryFeature val] : str ;
    public UnaryFeature unaryFeature() // throws RecognitionException [1]
    {   
        UnaryFeature val = default(UnaryFeature);

        string str12 = default(string);


        try 
    	{
            // Parser/Phonix.g:162:40: ( str )
            // Parser/Phonix.g:163:5: str
            {
            	PushFollow(FOLLOW_str_in_unaryFeature940);
            	str12 = str();
            	state.followingStackPointer--;

            	 val =  _phono.FeatureSet.Get<UnaryFeature>(str12); 

            }

        }

        catch (RecognitionException re) 
        {
            _parseError = true;
            Console.Error.WriteLine(String.Format(
                "{0} line {1}: Unexpected {2}",
                _currentFile, 
                re.Line,
                GetTokenErrorDisplay(re.Token))
            );
            Recover(input,re);
        }
        catch (ParseException parseEx)
        {
            // parse exceptions should propagate from their original source
            throw;
        }
        catch (PhonixException px)
        {
            IToken token = input.LT(-1);
            Console.Error.WriteLine(String.Format("{0} line {1}: {2}", _currentFile, token.Line, px.Message));
            _parseError = true;
        }
        catch (ArgumentNullException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        catch (NullReferenceException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        finally 
    	{
        }
        return val;
    }
    // $ANTLR end "unaryFeature"


    // $ANTLR start "binaryFeature"
    // Parser/Phonix.g:167:1: binaryFeature returns [BinaryFeature val] : str ;
    public BinaryFeature binaryFeature() // throws RecognitionException [1]
    {   
        BinaryFeature val = default(BinaryFeature);

        string str13 = default(string);


        try 
    	{
            // Parser/Phonix.g:167:42: ( str )
            // Parser/Phonix.g:168:5: str
            {
            	PushFollow(FOLLOW_str_in_binaryFeature966);
            	str13 = str();
            	state.followingStackPointer--;

            	 val =  _phono.FeatureSet.Get<BinaryFeature>(str13); 

            }

        }

        catch (RecognitionException re) 
        {
            _parseError = true;
            Console.Error.WriteLine(String.Format(
                "{0} line {1}: Unexpected {2}",
                _currentFile, 
                re.Line,
                GetTokenErrorDisplay(re.Token))
            );
            Recover(input,re);
        }
        catch (ParseException parseEx)
        {
            // parse exceptions should propagate from their original source
            throw;
        }
        catch (PhonixException px)
        {
            IToken token = input.LT(-1);
            Console.Error.WriteLine(String.Format("{0} line {1}: {2}", _currentFile, token.Line, px.Message));
            _parseError = true;
        }
        catch (ArgumentNullException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        catch (NullReferenceException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        finally 
    	{
        }
        return val;
    }
    // $ANTLR end "binaryFeature"


    // $ANTLR start "scalarFeature"
    // Parser/Phonix.g:172:1: scalarFeature returns [ScalarFeature val] : str ;
    public ScalarFeature scalarFeature() // throws RecognitionException [1]
    {   
        ScalarFeature val = default(ScalarFeature);

        string str14 = default(string);


        try 
    	{
            // Parser/Phonix.g:172:42: ( str )
            // Parser/Phonix.g:173:5: str
            {
            	PushFollow(FOLLOW_str_in_scalarFeature992);
            	str14 = str();
            	state.followingStackPointer--;

            	 val =  _phono.FeatureSet.Get<ScalarFeature>(str14); 

            }

        }

        catch (RecognitionException re) 
        {
            _parseError = true;
            Console.Error.WriteLine(String.Format(
                "{0} line {1}: Unexpected {2}",
                _currentFile, 
                re.Line,
                GetTokenErrorDisplay(re.Token))
            );
            Recover(input,re);
        }
        catch (ParseException parseEx)
        {
            // parse exceptions should propagate from their original source
            throw;
        }
        catch (PhonixException px)
        {
            IToken token = input.LT(-1);
            Console.Error.WriteLine(String.Format("{0} line {1}: {2}", _currentFile, token.Line, px.Message));
            _parseError = true;
        }
        catch (ArgumentNullException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        catch (NullReferenceException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        finally 
    	{
        }
        return val;
    }
    // $ANTLR end "scalarFeature"


    // $ANTLR start "nodeFeature"
    // Parser/Phonix.g:177:1: nodeFeature returns [NodeFeature val] : str ;
    public NodeFeature nodeFeature() // throws RecognitionException [1]
    {   
        NodeFeature val = default(NodeFeature);

        string str15 = default(string);


        try 
    	{
            // Parser/Phonix.g:177:38: ( str )
            // Parser/Phonix.g:178:5: str
            {
            	PushFollow(FOLLOW_str_in_nodeFeature1018);
            	str15 = str();
            	state.followingStackPointer--;

            	 val =  _phono.FeatureSet.Get<NodeFeature>(str15); 

            }

        }

        catch (RecognitionException re) 
        {
            _parseError = true;
            Console.Error.WriteLine(String.Format(
                "{0} line {1}: Unexpected {2}",
                _currentFile, 
                re.Line,
                GetTokenErrorDisplay(re.Token))
            );
            Recover(input,re);
        }
        catch (ParseException parseEx)
        {
            // parse exceptions should propagate from their original source
            throw;
        }
        catch (PhonixException px)
        {
            IToken token = input.LT(-1);
            Console.Error.WriteLine(String.Format("{0} line {1}: {2}", _currentFile, token.Line, px.Message));
            _parseError = true;
        }
        catch (ArgumentNullException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        catch (NullReferenceException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        finally 
    	{
        }
        return val;
    }
    // $ANTLR end "nodeFeature"


    // $ANTLR start "featureValueGroupDecl"
    // Parser/Phonix.g:184:1: featureValueGroupDecl : FEATURE LBRACE str RBRACE matrix ;
    public void featureValueGroupDecl() // throws RecognitionException [1]
    {   
        string str16 = default(string);

        FeatureMatrix matrix17 = default(FeatureMatrix);


        try 
    	{
            // Parser/Phonix.g:184:22: ( FEATURE LBRACE str RBRACE matrix )
            // Parser/Phonix.g:185:5: FEATURE LBRACE str RBRACE matrix
            {
            	Match(input,FEATURE,FOLLOW_FEATURE_in_featureValueGroupDecl1043); 
            	Match(input,LBRACE,FOLLOW_LBRACE_in_featureValueGroupDecl1045); 
            	PushFollow(FOLLOW_str_in_featureValueGroupDecl1047);
            	str16 = str();
            	state.followingStackPointer--;

            	Match(input,RBRACE,FOLLOW_RBRACE_in_featureValueGroupDecl1049); 
            	PushFollow(FOLLOW_matrix_in_featureValueGroupDecl1051);
            	matrix17 = matrix();
            	state.followingStackPointer--;

            	 _featureValueGroups[str16] = matrix17; 

            }

        }

        catch (RecognitionException re) 
        {
            _parseError = true;
            Console.Error.WriteLine(String.Format(
                "{0} line {1}: Unexpected {2}",
                _currentFile, 
                re.Line,
                GetTokenErrorDisplay(re.Token))
            );
            Recover(input,re);
        }
        catch (ParseException parseEx)
        {
            // parse exceptions should propagate from their original source
            throw;
        }
        catch (PhonixException px)
        {
            IToken token = input.LT(-1);
            Console.Error.WriteLine(String.Format("{0} line {1}: {2}", _currentFile, token.Line, px.Message));
            _parseError = true;
        }
        catch (ArgumentNullException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        catch (NullReferenceException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        finally 
    	{
        }
        return ;
    }
    // $ANTLR end "featureValueGroupDecl"


    // $ANTLR start "featureValueGroup"
    // Parser/Phonix.g:189:1: featureValueGroup returns [IEnumerable<FeatureValue> val] : LBRACE str RBRACE ;
    public IEnumerable<FeatureValue> featureValueGroup() // throws RecognitionException [1]
    {   
        IEnumerable<FeatureValue> val = default(IEnumerable<FeatureValue>);

        string str18 = default(string);


        try 
    	{
            // Parser/Phonix.g:189:58: ( LBRACE str RBRACE )
            // Parser/Phonix.g:190:5: LBRACE str RBRACE
            {
            	Match(input,LBRACE,FOLLOW_LBRACE_in_featureValueGroup1077); 
            	PushFollow(FOLLOW_str_in_featureValueGroup1079);
            	str18 = str();
            	state.followingStackPointer--;

            	Match(input,RBRACE,FOLLOW_RBRACE_in_featureValueGroup1081); 
            	 
            	        if (!_featureValueGroups.TryGetValue(str18, out val))
            	        {
            	            throw new FeatureValueGroupNotFoundException(str18);
            	        }
            	    

            }

        }

        catch (RecognitionException re) 
        {
            _parseError = true;
            Console.Error.WriteLine(String.Format(
                "{0} line {1}: Unexpected {2}",
                _currentFile, 
                re.Line,
                GetTokenErrorDisplay(re.Token))
            );
            Recover(input,re);
        }
        catch (ParseException parseEx)
        {
            // parse exceptions should propagate from their original source
            throw;
        }
        catch (PhonixException px)
        {
            IToken token = input.LT(-1);
            Console.Error.WriteLine(String.Format("{0} line {1}: {2}", _currentFile, token.Line, px.Message));
            _parseError = true;
        }
        catch (ArgumentNullException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        catch (NullReferenceException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        finally 
    	{
        }
        return val;
    }
    // $ANTLR end "featureValueGroup"


    // $ANTLR start "symbolDecl"
    // Parser/Phonix.g:201:1: symbolDecl : SYMBOL str ( paramList )? matrix ;
    public void symbolDecl() // throws RecognitionException [1]
    {   
        string str19 = default(string);

        FeatureMatrix matrix20 = default(FeatureMatrix);

        ParamList paramList21 = default(ParamList);


        try 
    	{
            // Parser/Phonix.g:201:11: ( SYMBOL str ( paramList )? matrix )
            // Parser/Phonix.g:202:5: SYMBOL str ( paramList )? matrix
            {
            	Match(input,SYMBOL,FOLLOW_SYMBOL_in_symbolDecl1107); 
            	PushFollow(FOLLOW_str_in_symbolDecl1109);
            	str19 = str();
            	state.followingStackPointer--;

            	// Parser/Phonix.g:202:16: ( paramList )?
            	int alt6 = 2;
            	int LA6_0 = input.LA(1);

            	if ( (LA6_0 == LPAREN) )
            	{
            	    alt6 = 1;
            	}
            	switch (alt6) 
            	{
            	    case 1 :
            	        // Parser/Phonix.g:202:16: paramList
            	        {
            	        	PushFollow(FOLLOW_paramList_in_symbolDecl1111);
            	        	paramList21 = paramList();
            	        	state.followingStackPointer--;


            	        }
            	        break;

            	}

            	PushFollow(FOLLOW_matrix_in_symbolDecl1114);
            	matrix20 = matrix();
            	state.followingStackPointer--;

            	 Util.MakeAndAddSymbol(str19, matrix20, paramList21, _phono.SymbolSet); 

            }

        }

        catch (RecognitionException re) 
        {
            _parseError = true;
            Console.Error.WriteLine(String.Format(
                "{0} line {1}: Unexpected {2}",
                _currentFile, 
                re.Line,
                GetTokenErrorDisplay(re.Token))
            );
            Recover(input,re);
        }
        catch (ParseException parseEx)
        {
            // parse exceptions should propagate from their original source
            throw;
        }
        catch (PhonixException px)
        {
            IToken token = input.LT(-1);
            Console.Error.WriteLine(String.Format("{0} line {1}: {2}", _currentFile, token.Line, px.Message));
            _parseError = true;
        }
        catch (ArgumentNullException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        catch (NullReferenceException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        finally 
    	{
        }
        return ;
    }
    // $ANTLR end "symbolDecl"


    // $ANTLR start "symbolStr"
    // Parser/Phonix.g:206:1: symbolStr returns [List<Symbol> val] : str ;
    public List<Symbol> symbolStr() // throws RecognitionException [1]
    {   
        List<Symbol> val = default(List<Symbol>);

        string str22 = default(string);


         val =  new List<Symbol>(); 
        try 
    	{
            // Parser/Phonix.g:207:37: ( str )
            // Parser/Phonix.g:208:5: str
            {
            	PushFollow(FOLLOW_str_in_symbolStr1145);
            	str22 = str();
            	state.followingStackPointer--;

            	 val =  _phono.SymbolSet.SplitSymbols(str22); 

            }

        }

        catch (RecognitionException re) 
        {
            _parseError = true;
            Console.Error.WriteLine(String.Format(
                "{0} line {1}: Unexpected {2}",
                _currentFile, 
                re.Line,
                GetTokenErrorDisplay(re.Token))
            );
            Recover(input,re);
        }
        catch (ParseException parseEx)
        {
            // parse exceptions should propagate from their original source
            throw;
        }
        catch (PhonixException px)
        {
            IToken token = input.LT(-1);
            Console.Error.WriteLine(String.Format("{0} line {1}: {2}", _currentFile, token.Line, px.Message));
            _parseError = true;
        }
        catch (ArgumentNullException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        catch (NullReferenceException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        finally 
    	{
        }
        return val;
    }
    // $ANTLR end "symbolStr"


    // $ANTLR start "ruleDecl"
    // Parser/Phonix.g:214:1: ruleDecl : RULE str ( paramList )? rule ;
    public void ruleDecl() // throws RecognitionException [1]
    {   
        string str23 = default(string);

        PhonixParser.rule_return rule24 = default(PhonixParser.rule_return);

        ParamList paramList25 = default(ParamList);


        try 
    	{
            // Parser/Phonix.g:214:9: ( RULE str ( paramList )? rule )
            // Parser/Phonix.g:215:5: RULE str ( paramList )? rule
            {
            	Match(input,RULE,FOLLOW_RULE_in_ruleDecl1171); 
            	PushFollow(FOLLOW_str_in_ruleDecl1173);
            	str23 = str();
            	state.followingStackPointer--;

            	// Parser/Phonix.g:215:14: ( paramList )?
            	int alt7 = 2;
            	int LA7_0 = input.LA(1);

            	if ( (LA7_0 == LPAREN) )
            	{
            	    alt7 = 1;
            	}
            	switch (alt7) 
            	{
            	    case 1 :
            	        // Parser/Phonix.g:215:14: paramList
            	        {
            	        	PushFollow(FOLLOW_paramList_in_ruleDecl1175);
            	        	paramList25 = paramList();
            	        	state.followingStackPointer--;


            	        }
            	        break;

            	}

            	PushFollow(FOLLOW_rule_in_ruleDecl1178);
            	rule24 = rule();
            	state.followingStackPointer--;

            	 Util.MakeAndAddRule(str23, ((rule24 != null) ? rule24.action : default(List<IRuleSegment>)), ((rule24 != null) ? rule24.context : default(RuleContext)), ((rule24 != null) ? rule24.excluded : default(RuleContext)), paramList25, _phono.RuleSet); 

            }

        }

        catch (RecognitionException re) 
        {
            _parseError = true;
            Console.Error.WriteLine(String.Format(
                "{0} line {1}: Unexpected {2}",
                _currentFile, 
                re.Line,
                GetTokenErrorDisplay(re.Token))
            );
            Recover(input,re);
        }
        catch (ParseException parseEx)
        {
            // parse exceptions should propagate from their original source
            throw;
        }
        catch (PhonixException px)
        {
            IToken token = input.LT(-1);
            Console.Error.WriteLine(String.Format("{0} line {1}: {2}", _currentFile, token.Line, px.Message));
            _parseError = true;
        }
        catch (ArgumentNullException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        catch (NullReferenceException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        finally 
    	{
        }
        return ;
    }
    // $ANTLR end "ruleDecl"

    public class rule_return : ParserRuleReturnScope
    {
        public List<IRuleSegment> action;
        public RuleContext context;
        public RuleContext excluded;
    };

    // $ANTLR start "rule"
    // Parser/Phonix.g:219:1: rule returns [List<IRuleSegment> action, RuleContext context, RuleContext excluded] : ruleAction ( SLASH (ctx= ruleContext ( SLASH )? )? ( SLASH excl= ruleContext )? )? ;
    public PhonixParser.rule_return rule() // throws RecognitionException [1]
    {   
        PhonixParser.rule_return retval = new PhonixParser.rule_return();
        retval.Start = input.LT(1);

        RuleContext ctx = default(RuleContext);

        RuleContext excl = default(RuleContext);

        List<IRuleSegment> ruleAction26 = default(List<IRuleSegment>);


        try 
    	{
            // Parser/Phonix.g:219:84: ( ruleAction ( SLASH (ctx= ruleContext ( SLASH )? )? ( SLASH excl= ruleContext )? )? )
            // Parser/Phonix.g:220:5: ruleAction ( SLASH (ctx= ruleContext ( SLASH )? )? ( SLASH excl= ruleContext )? )?
            {
            	PushFollow(FOLLOW_ruleAction_in_rule1204);
            	ruleAction26 = ruleAction();
            	state.followingStackPointer--;

            	 retval.action =  ruleAction26; 
            	// Parser/Phonix.g:221:5: ( SLASH (ctx= ruleContext ( SLASH )? )? ( SLASH excl= ruleContext )? )?
            	int alt11 = 2;
            	int LA11_0 = input.LA(1);

            	if ( (LA11_0 == SLASH) )
            	{
            	    alt11 = 1;
            	}
            	switch (alt11) 
            	{
            	    case 1 :
            	        // Parser/Phonix.g:222:9: SLASH (ctx= ruleContext ( SLASH )? )? ( SLASH excl= ruleContext )?
            	        {
            	        	Match(input,SLASH,FOLLOW_SLASH_in_rule1222); 
            	        	// Parser/Phonix.g:222:15: (ctx= ruleContext ( SLASH )? )?
            	        	int alt9 = 2;
            	        	int LA9_0 = input.LA(1);

            	        	if ( (LA9_0 == LBRACE || LA9_0 == LPAREN || (LA9_0 >= UNDERSCORE && LA9_0 <= BOUNDARY) || (LA9_0 >= NUMBER && LA9_0 <= QSTR)) )
            	        	{
            	        	    alt9 = 1;
            	        	}
            	        	switch (alt9) 
            	        	{
            	        	    case 1 :
            	        	        // Parser/Phonix.g:222:17: ctx= ruleContext ( SLASH )?
            	        	        {
            	        	        	PushFollow(FOLLOW_ruleContext_in_rule1228);
            	        	        	ctx = ruleContext();
            	        	        	state.followingStackPointer--;

            	        	        	 retval.context =  ctx; 
            	        	        	// Parser/Phonix.g:222:58: ( SLASH )?
            	        	        	int alt8 = 2;
            	        	        	int LA8_0 = input.LA(1);

            	        	        	if ( (LA8_0 == SLASH) )
            	        	        	{
            	        	        	    int LA8_1 = input.LA(2);

            	        	        	    if ( (LA8_1 == EOF || (LA8_1 >= IMPORT && LA8_1 <= SYLLABLE) || LA8_1 == SLASH) )
            	        	        	    {
            	        	        	        alt8 = 1;
            	        	        	    }
            	        	        	}
            	        	        	switch (alt8) 
            	        	        	{
            	        	        	    case 1 :
            	        	        	        // Parser/Phonix.g:222:58: SLASH
            	        	        	        {
            	        	        	        	Match(input,SLASH,FOLLOW_SLASH_in_rule1232); 

            	        	        	        }
            	        	        	        break;

            	        	        	}


            	        	        }
            	        	        break;

            	        	}

            	        	// Parser/Phonix.g:223:9: ( SLASH excl= ruleContext )?
            	        	int alt10 = 2;
            	        	int LA10_0 = input.LA(1);

            	        	if ( (LA10_0 == SLASH) )
            	        	{
            	        	    alt10 = 1;
            	        	}
            	        	switch (alt10) 
            	        	{
            	        	    case 1 :
            	        	        // Parser/Phonix.g:223:11: SLASH excl= ruleContext
            	        	        {
            	        	        	Match(input,SLASH,FOLLOW_SLASH_in_rule1248); 
            	        	        	PushFollow(FOLLOW_ruleContext_in_rule1252);
            	        	        	excl = ruleContext();
            	        	        	state.followingStackPointer--;

            	        	        	 retval.excluded =  excl; 

            	        	        }
            	        	        break;

            	        	}


            	        }
            	        break;

            	}


            }

            retval.Stop = input.LT(-1);

        }

        catch (RecognitionException re) 
        {
            _parseError = true;
            Console.Error.WriteLine(String.Format(
                "{0} line {1}: Unexpected {2}",
                _currentFile, 
                re.Line,
                GetTokenErrorDisplay(re.Token))
            );
            Recover(input,re);
        }
        catch (ParseException parseEx)
        {
            // parse exceptions should propagate from their original source
            throw;
        }
        catch (PhonixException px)
        {
            IToken token = input.LT(-1);
            Console.Error.WriteLine(String.Format("{0} line {1}: {2}", _currentFile, token.Line, px.Message));
            _parseError = true;
        }
        catch (ArgumentNullException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        catch (NullReferenceException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        finally 
    	{
        }
        return retval;
    }
    // $ANTLR end "rule"


    // $ANTLR start "ruleAction"
    // Parser/Phonix.g:227:1: ruleAction returns [List<IRuleSegment> val] : ( nullableMatchTerm )+ ARROW ( actionTerm )+ ;
    public List<IRuleSegment> ruleAction() // throws RecognitionException [1]
    {   
        List<IRuleSegment> val = default(List<IRuleSegment>);

        IEnumerable<IMatrixMatcher> nullableMatchTerm27 = default(IEnumerable<IMatrixMatcher>);

        IEnumerable<IMatrixCombiner> actionTerm28 = default(IEnumerable<IMatrixCombiner>);


         
                var left = new List<IMatrixMatcher>(); 
                var right = new List<IMatrixCombiner>(); 
            
        try 
    	{
            // Parser/Phonix.g:231:6: ( ( nullableMatchTerm )+ ARROW ( actionTerm )+ )
            // Parser/Phonix.g:232:5: ( nullableMatchTerm )+ ARROW ( actionTerm )+
            {
            	// Parser/Phonix.g:232:5: ( nullableMatchTerm )+
            	int cnt12 = 0;
            	do 
            	{
            	    int alt12 = 2;
            	    int LA12_0 = input.LA(1);

            	    if ( (LA12_0 == NULL || LA12_0 == LBRACE || (LA12_0 >= NUMBER && LA12_0 <= QSTR)) )
            	    {
            	        alt12 = 1;
            	    }


            	    switch (alt12) 
            		{
            			case 1 :
            			    // Parser/Phonix.g:232:6: nullableMatchTerm
            			    {
            			    	PushFollow(FOLLOW_nullableMatchTerm_in_ruleAction1291);
            			    	nullableMatchTerm27 = nullableMatchTerm();
            			    	state.followingStackPointer--;

            			    	 left.AddRange(nullableMatchTerm27); 

            			    }
            			    break;

            			default:
            			    if ( cnt12 >= 1 ) goto loop12;
            		            EarlyExitException eee12 =
            		                new EarlyExitException(12, input);
            		            throw eee12;
            	    }
            	    cnt12++;
            	} while (true);

            	loop12:
            		;	// Stops C# compiler whining that label 'loop12' has no statements

            	Match(input,ARROW,FOLLOW_ARROW_in_ruleAction1301); 
            	// Parser/Phonix.g:234:5: ( actionTerm )+
            	int cnt13 = 0;
            	do 
            	{
            	    int alt13 = 2;
            	    int LA13_0 = input.LA(1);

            	    if ( (LA13_0 == NULL || LA13_0 == LBRACE || (LA13_0 >= NUMBER && LA13_0 <= QSTR)) )
            	    {
            	        alt13 = 1;
            	    }


            	    switch (alt13) 
            		{
            			case 1 :
            			    // Parser/Phonix.g:234:6: actionTerm
            			    {
            			    	PushFollow(FOLLOW_actionTerm_in_ruleAction1309);
            			    	actionTerm28 = actionTerm();
            			    	state.followingStackPointer--;

            			    	 right.AddRange(actionTerm28); 

            			    }
            			    break;

            			default:
            			    if ( cnt13 >= 1 ) goto loop13;
            		            EarlyExitException eee13 =
            		                new EarlyExitException(13, input);
            		            throw eee13;
            	    }
            	    cnt13++;
            	} while (true);

            	loop13:
            		;	// Stops C# compiler whining that label 'loop13' has no statements

            	 val =  Util.MakeRuleAction(left, right); 

            }

        }

        catch (RecognitionException re) 
        {
            _parseError = true;
            Console.Error.WriteLine(String.Format(
                "{0} line {1}: Unexpected {2}",
                _currentFile, 
                re.Line,
                GetTokenErrorDisplay(re.Token))
            );
            Recover(input,re);
        }
        catch (ParseException parseEx)
        {
            // parse exceptions should propagate from their original source
            throw;
        }
        catch (PhonixException px)
        {
            IToken token = input.LT(-1);
            Console.Error.WriteLine(String.Format("{0} line {1}: {2}", _currentFile, token.Line, px.Message));
            _parseError = true;
        }
        catch (ArgumentNullException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        catch (NullReferenceException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        finally 
    	{
        }
        return val;
    }
    // $ANTLR end "ruleAction"


    // $ANTLR start "matchTerm"
    // Parser/Phonix.g:238:1: matchTerm returns [IEnumerable<IMatrixMatcher> val] : ( matchableMatrix | symbolStr );
    public IEnumerable<IMatrixMatcher> matchTerm() // throws RecognitionException [1]
    {   
        IEnumerable<IMatrixMatcher> val = default(IEnumerable<IMatrixMatcher>);

        IEnumerable<IMatchable> matchableMatrix29 = default(IEnumerable<IMatchable>);

        List<Symbol> symbolStr30 = default(List<Symbol>);


        try 
    	{
            // Parser/Phonix.g:238:52: ( matchableMatrix | symbolStr )
            int alt14 = 2;
            int LA14_0 = input.LA(1);

            if ( (LA14_0 == LBRACE) )
            {
                alt14 = 1;
            }
            else if ( ((LA14_0 >= NUMBER && LA14_0 <= QSTR)) )
            {
                alt14 = 2;
            }
            else 
            {
                NoViableAltException nvae_d14s0 =
                    new NoViableAltException("", 14, 0, input);

                throw nvae_d14s0;
            }
            switch (alt14) 
            {
                case 1 :
                    // Parser/Phonix.g:239:9: matchableMatrix
                    {
                    	PushFollow(FOLLOW_matchableMatrix_in_matchTerm1343);
                    	matchableMatrix29 = matchableMatrix();
                    	state.followingStackPointer--;

                    	 val =  new IMatrixMatcher[] { new MatrixMatcher(matchableMatrix29) }; 

                    }
                    break;
                case 2 :
                    // Parser/Phonix.g:240:9: symbolStr
                    {
                    	PushFollow(FOLLOW_symbolStr_in_matchTerm1355);
                    	symbolStr30 = symbolStr();
                    	state.followingStackPointer--;

                    	 val =  symbolStr30.ConvertAll<IMatrixMatcher>(s => s); 

                    }
                    break;

            }
        }

        catch (RecognitionException re) 
        {
            _parseError = true;
            Console.Error.WriteLine(String.Format(
                "{0} line {1}: Unexpected {2}",
                _currentFile, 
                re.Line,
                GetTokenErrorDisplay(re.Token))
            );
            Recover(input,re);
        }
        catch (ParseException parseEx)
        {
            // parse exceptions should propagate from their original source
            throw;
        }
        catch (PhonixException px)
        {
            IToken token = input.LT(-1);
            Console.Error.WriteLine(String.Format("{0} line {1}: {2}", _currentFile, token.Line, px.Message));
            _parseError = true;
        }
        catch (ArgumentNullException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        catch (NullReferenceException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        finally 
    	{
        }
        return val;
    }
    // $ANTLR end "matchTerm"


    // $ANTLR start "nullableMatchTerm"
    // Parser/Phonix.g:243:1: nullableMatchTerm returns [IEnumerable<IMatrixMatcher> val] : ( matchTerm | NULL );
    public IEnumerable<IMatrixMatcher> nullableMatchTerm() // throws RecognitionException [1]
    {   
        IEnumerable<IMatrixMatcher> val = default(IEnumerable<IMatrixMatcher>);

        IEnumerable<IMatrixMatcher> matchTerm31 = default(IEnumerable<IMatrixMatcher>);


        try 
    	{
            // Parser/Phonix.g:243:60: ( matchTerm | NULL )
            int alt15 = 2;
            int LA15_0 = input.LA(1);

            if ( (LA15_0 == LBRACE || (LA15_0 >= NUMBER && LA15_0 <= QSTR)) )
            {
                alt15 = 1;
            }
            else if ( (LA15_0 == NULL) )
            {
                alt15 = 2;
            }
            else 
            {
                NoViableAltException nvae_d15s0 =
                    new NoViableAltException("", 15, 0, input);

                throw nvae_d15s0;
            }
            switch (alt15) 
            {
                case 1 :
                    // Parser/Phonix.g:244:9: matchTerm
                    {
                    	PushFollow(FOLLOW_matchTerm_in_nullableMatchTerm1381);
                    	matchTerm31 = matchTerm();
                    	state.followingStackPointer--;

                    	 val =  matchTerm31; 

                    }
                    break;
                case 2 :
                    // Parser/Phonix.g:245:9: NULL
                    {
                    	Match(input,NULL,FOLLOW_NULL_in_nullableMatchTerm1393); 
                    	 val =  new IMatrixMatcher[] { null }; 

                    }
                    break;

            }
        }

        catch (RecognitionException re) 
        {
            _parseError = true;
            Console.Error.WriteLine(String.Format(
                "{0} line {1}: Unexpected {2}",
                _currentFile, 
                re.Line,
                GetTokenErrorDisplay(re.Token))
            );
            Recover(input,re);
        }
        catch (ParseException parseEx)
        {
            // parse exceptions should propagate from their original source
            throw;
        }
        catch (PhonixException px)
        {
            IToken token = input.LT(-1);
            Console.Error.WriteLine(String.Format("{0} line {1}: {2}", _currentFile, token.Line, px.Message));
            _parseError = true;
        }
        catch (ArgumentNullException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        catch (NullReferenceException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        finally 
    	{
        }
        return val;
    }
    // $ANTLR end "nullableMatchTerm"


    // $ANTLR start "optionalMatchTerm"
    // Parser/Phonix.g:248:1: optionalMatchTerm returns [IEnumerable<IMatrixMatcher> val] : LPAREN ( matchTerm )+ RPAREN ;
    public IEnumerable<IMatrixMatcher> optionalMatchTerm() // throws RecognitionException [1]
    {   
        IEnumerable<IMatrixMatcher> val = default(IEnumerable<IMatrixMatcher>);

        IEnumerable<IMatrixMatcher> matchTerm32 = default(IEnumerable<IMatrixMatcher>);


         var list = new List<IMatrixMatcher>(); val =  list; 
        try 
    	{
            // Parser/Phonix.g:249:62: ( LPAREN ( matchTerm )+ RPAREN )
            // Parser/Phonix.g:250:5: LPAREN ( matchTerm )+ RPAREN
            {
            	Match(input,LPAREN,FOLLOW_LPAREN_in_optionalMatchTerm1420); 
            	// Parser/Phonix.g:250:12: ( matchTerm )+
            	int cnt16 = 0;
            	do 
            	{
            	    int alt16 = 2;
            	    int LA16_0 = input.LA(1);

            	    if ( (LA16_0 == LBRACE || (LA16_0 >= NUMBER && LA16_0 <= QSTR)) )
            	    {
            	        alt16 = 1;
            	    }


            	    switch (alt16) 
            		{
            			case 1 :
            			    // Parser/Phonix.g:250:14: matchTerm
            			    {
            			    	PushFollow(FOLLOW_matchTerm_in_optionalMatchTerm1424);
            			    	matchTerm32 = matchTerm();
            			    	state.followingStackPointer--;

            			    	 list.AddRange(matchTerm32); 

            			    }
            			    break;

            			default:
            			    if ( cnt16 >= 1 ) goto loop16;
            		            EarlyExitException eee16 =
            		                new EarlyExitException(16, input);
            		            throw eee16;
            	    }
            	    cnt16++;
            	} while (true);

            	loop16:
            		;	// Stops C# compiler whining that label 'loop16' has no statements

            	Match(input,RPAREN,FOLLOW_RPAREN_in_optionalMatchTerm1430); 

            }

        }

        catch (RecognitionException re) 
        {
            _parseError = true;
            Console.Error.WriteLine(String.Format(
                "{0} line {1}: Unexpected {2}",
                _currentFile, 
                re.Line,
                GetTokenErrorDisplay(re.Token))
            );
            Recover(input,re);
        }
        catch (ParseException parseEx)
        {
            // parse exceptions should propagate from their original source
            throw;
        }
        catch (PhonixException px)
        {
            IToken token = input.LT(-1);
            Console.Error.WriteLine(String.Format("{0} line {1}: {2}", _currentFile, token.Line, px.Message));
            _parseError = true;
        }
        catch (ArgumentNullException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        catch (NullReferenceException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        finally 
    	{
        }
        return val;
    }
    // $ANTLR end "optionalMatchTerm"


    // $ANTLR start "actionTerm"
    // Parser/Phonix.g:252:1: actionTerm returns [IEnumerable<IMatrixCombiner> val] : ( combinableMatrix | symbolStr | NULL );
    public IEnumerable<IMatrixCombiner> actionTerm() // throws RecognitionException [1]
    {   
        IEnumerable<IMatrixCombiner> val = default(IEnumerable<IMatrixCombiner>);

        IEnumerable<ICombinable> combinableMatrix33 = default(IEnumerable<ICombinable>);

        List<Symbol> symbolStr34 = default(List<Symbol>);


        try 
    	{
            // Parser/Phonix.g:252:54: ( combinableMatrix | symbolStr | NULL )
            int alt17 = 3;
            switch ( input.LA(1) ) 
            {
            case LBRACE:
            	{
                alt17 = 1;
                }
                break;
            case NUMBER:
            case LABEL:
            case STR:
            case QSTR:
            	{
                alt17 = 2;
                }
                break;
            case NULL:
            	{
                alt17 = 3;
                }
                break;
            	default:
            	    NoViableAltException nvae_d17s0 =
            	        new NoViableAltException("", 17, 0, input);

            	    throw nvae_d17s0;
            }

            switch (alt17) 
            {
                case 1 :
                    // Parser/Phonix.g:253:9: combinableMatrix
                    {
                    	PushFollow(FOLLOW_combinableMatrix_in_actionTerm1451);
                    	combinableMatrix33 = combinableMatrix();
                    	state.followingStackPointer--;

                    	 val =  new IMatrixCombiner[] { new MatrixCombiner(combinableMatrix33) }; 

                    }
                    break;
                case 2 :
                    // Parser/Phonix.g:254:9: symbolStr
                    {
                    	PushFollow(FOLLOW_symbolStr_in_actionTerm1463);
                    	symbolStr34 = symbolStr();
                    	state.followingStackPointer--;

                    	 val =  symbolStr34.ConvertAll<IMatrixCombiner>(s => s); 

                    }
                    break;
                case 3 :
                    // Parser/Phonix.g:255:9: NULL
                    {
                    	Match(input,NULL,FOLLOW_NULL_in_actionTerm1475); 
                    	 val =  new IMatrixCombiner[] { null }; 

                    }
                    break;

            }
        }

        catch (RecognitionException re) 
        {
            _parseError = true;
            Console.Error.WriteLine(String.Format(
                "{0} line {1}: Unexpected {2}",
                _currentFile, 
                re.Line,
                GetTokenErrorDisplay(re.Token))
            );
            Recover(input,re);
        }
        catch (ParseException parseEx)
        {
            // parse exceptions should propagate from their original source
            throw;
        }
        catch (PhonixException px)
        {
            IToken token = input.LT(-1);
            Console.Error.WriteLine(String.Format("{0} line {1}: {2}", _currentFile, token.Line, px.Message));
            _parseError = true;
        }
        catch (ArgumentNullException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        catch (NullReferenceException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        finally 
    	{
        }
        return val;
    }
    // $ANTLR end "actionTerm"


    // $ANTLR start "ruleContext"
    // Parser/Phonix.g:258:1: ruleContext returns [RuleContext val] : ( BOUNDARY )? (left= contextTerm )* UNDERSCORE (right= contextTerm )* ( BOUNDARY )? ;
    public RuleContext ruleContext() // throws RecognitionException [1]
    {   
        RuleContext val = default(RuleContext);

        IEnumerable<IRuleSegment> left = default(IEnumerable<IRuleSegment>);

        IEnumerable<IRuleSegment> right = default(IEnumerable<IRuleSegment>);


         val =  new RuleContext(); 
        try 
    	{
            // Parser/Phonix.g:259:36: ( ( BOUNDARY )? (left= contextTerm )* UNDERSCORE (right= contextTerm )* ( BOUNDARY )? )
            // Parser/Phonix.g:260:5: ( BOUNDARY )? (left= contextTerm )* UNDERSCORE (right= contextTerm )* ( BOUNDARY )?
            {
            	// Parser/Phonix.g:260:5: ( BOUNDARY )?
            	int alt18 = 2;
            	int LA18_0 = input.LA(1);

            	if ( (LA18_0 == BOUNDARY) )
            	{
            	    alt18 = 1;
            	}
            	switch (alt18) 
            	{
            	    case 1 :
            	        // Parser/Phonix.g:260:6: BOUNDARY
            	        {
            	        	Match(input,BOUNDARY,FOLLOW_BOUNDARY_in_ruleContext1503); 
            	        	 val.Left.Add(WordBoundary.Left); 

            	        }
            	        break;

            	}

            	// Parser/Phonix.g:261:5: (left= contextTerm )*
            	do 
            	{
            	    int alt19 = 2;
            	    int LA19_0 = input.LA(1);

            	    if ( (LA19_0 == LBRACE || LA19_0 == LPAREN || (LA19_0 >= NUMBER && LA19_0 <= QSTR)) )
            	    {
            	        alt19 = 1;
            	    }


            	    switch (alt19) 
            		{
            			case 1 :
            			    // Parser/Phonix.g:261:6: left= contextTerm
            			    {
            			    	PushFollow(FOLLOW_contextTerm_in_ruleContext1517);
            			    	left = contextTerm();
            			    	state.followingStackPointer--;

            			    	 val.Left.AddRange(left); 

            			    }
            			    break;

            			default:
            			    goto loop19;
            	    }
            	} while (true);

            	loop19:
            		;	// Stops C# compiler whining that label 'loop19' has no statements

            	Match(input,UNDERSCORE,FOLLOW_UNDERSCORE_in_ruleContext1528); 
            	// Parser/Phonix.g:263:5: (right= contextTerm )*
            	do 
            	{
            	    int alt20 = 2;
            	    int LA20_0 = input.LA(1);

            	    if ( (LA20_0 == LBRACE || LA20_0 == LPAREN || (LA20_0 >= NUMBER && LA20_0 <= QSTR)) )
            	    {
            	        alt20 = 1;
            	    }


            	    switch (alt20) 
            		{
            			case 1 :
            			    // Parser/Phonix.g:263:6: right= contextTerm
            			    {
            			    	PushFollow(FOLLOW_contextTerm_in_ruleContext1537);
            			    	right = contextTerm();
            			    	state.followingStackPointer--;

            			    	 val.Right.AddRange(right); 

            			    }
            			    break;

            			default:
            			    goto loop20;
            	    }
            	} while (true);

            	loop20:
            		;	// Stops C# compiler whining that label 'loop20' has no statements

            	// Parser/Phonix.g:264:5: ( BOUNDARY )?
            	int alt21 = 2;
            	int LA21_0 = input.LA(1);

            	if ( (LA21_0 == BOUNDARY) )
            	{
            	    alt21 = 1;
            	}
            	switch (alt21) 
            	{
            	    case 1 :
            	        // Parser/Phonix.g:264:6: BOUNDARY
            	        {
            	        	Match(input,BOUNDARY,FOLLOW_BOUNDARY_in_ruleContext1549); 
            	        	 val.Right.Add(WordBoundary.Right); 

            	        }
            	        break;

            	}


            }

        }

        catch (RecognitionException re) 
        {
            _parseError = true;
            Console.Error.WriteLine(String.Format(
                "{0} line {1}: Unexpected {2}",
                _currentFile, 
                re.Line,
                GetTokenErrorDisplay(re.Token))
            );
            Recover(input,re);
        }
        catch (ParseException parseEx)
        {
            // parse exceptions should propagate from their original source
            throw;
        }
        catch (PhonixException px)
        {
            IToken token = input.LT(-1);
            Console.Error.WriteLine(String.Format("{0} line {1}: {2}", _currentFile, token.Line, px.Message));
            _parseError = true;
        }
        catch (ArgumentNullException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        catch (NullReferenceException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        finally 
    	{
        }
        return val;
    }
    // $ANTLR end "ruleContext"


    // $ANTLR start "contextTerm"
    // Parser/Phonix.g:267:1: contextTerm returns [IEnumerable<IRuleSegment> val] : ( matchableMatrix | symbolStr | multiTerm );
    public IEnumerable<IRuleSegment> contextTerm() // throws RecognitionException [1]
    {   
        IEnumerable<IRuleSegment> val = default(IEnumerable<IRuleSegment>);

        IEnumerable<IMatchable> matchableMatrix35 = default(IEnumerable<IMatchable>);

        List<Symbol> symbolStr36 = default(List<Symbol>);

        MultiSegment multiTerm37 = default(MultiSegment);


         val =  new List<IRuleSegment>(); 
        try 
    	{
            // Parser/Phonix.g:268:43: ( matchableMatrix | symbolStr | multiTerm )
            int alt22 = 3;
            switch ( input.LA(1) ) 
            {
            case LBRACE:
            	{
                alt22 = 1;
                }
                break;
            case NUMBER:
            case LABEL:
            case STR:
            case QSTR:
            	{
                alt22 = 2;
                }
                break;
            case LPAREN:
            	{
                alt22 = 3;
                }
                break;
            	default:
            	    NoViableAltException nvae_d22s0 =
            	        new NoViableAltException("", 22, 0, input);

            	    throw nvae_d22s0;
            }

            switch (alt22) 
            {
                case 1 :
                    // Parser/Phonix.g:269:9: matchableMatrix
                    {
                    	PushFollow(FOLLOW_matchableMatrix_in_contextTerm1582);
                    	matchableMatrix35 = matchableMatrix();
                    	state.followingStackPointer--;

                    	 val =  new IRuleSegment[] { new ContextSegment(new MatrixMatcher(matchableMatrix35)) }; 

                    }
                    break;
                case 2 :
                    // Parser/Phonix.g:270:9: symbolStr
                    {
                    	PushFollow(FOLLOW_symbolStr_in_contextTerm1594);
                    	symbolStr36 = symbolStr();
                    	state.followingStackPointer--;

                    	 val =  symbolStr36.ConvertAll<IRuleSegment>(s => new ContextSegment(s)); 

                    }
                    break;
                case 3 :
                    // Parser/Phonix.g:271:9: multiTerm
                    {
                    	PushFollow(FOLLOW_multiTerm_in_contextTerm1606);
                    	multiTerm37 = multiTerm();
                    	state.followingStackPointer--;

                    	 val =  new IRuleSegment[] { multiTerm37 }; 

                    }
                    break;

            }
        }

        catch (RecognitionException re) 
        {
            _parseError = true;
            Console.Error.WriteLine(String.Format(
                "{0} line {1}: Unexpected {2}",
                _currentFile, 
                re.Line,
                GetTokenErrorDisplay(re.Token))
            );
            Recover(input,re);
        }
        catch (ParseException parseEx)
        {
            // parse exceptions should propagate from their original source
            throw;
        }
        catch (PhonixException px)
        {
            IToken token = input.LT(-1);
            Console.Error.WriteLine(String.Format("{0} line {1}: {2}", _currentFile, token.Line, px.Message));
            _parseError = true;
        }
        catch (ArgumentNullException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        catch (NullReferenceException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        finally 
    	{
        }
        return val;
    }
    // $ANTLR end "contextTerm"


    // $ANTLR start "multiTerm"
    // Parser/Phonix.g:274:1: multiTerm returns [MultiSegment val] : optionalMatchTerm ( NULL | PLUS )? ;
    public MultiSegment multiTerm() // throws RecognitionException [1]
    {   
        MultiSegment val = default(MultiSegment);

        IEnumerable<IMatrixMatcher> optionalMatchTerm38 = default(IEnumerable<IMatrixMatcher>);


        try 
    	{
            // Parser/Phonix.g:274:37: ( optionalMatchTerm ( NULL | PLUS )? )
            // Parser/Phonix.g:275:5: optionalMatchTerm ( NULL | PLUS )?
            {
            	PushFollow(FOLLOW_optionalMatchTerm_in_multiTerm1628);
            	optionalMatchTerm38 = optionalMatchTerm();
            	state.followingStackPointer--;


            	        var inner = optionalMatchTerm38.ToList().ConvertAll<IRuleSegment>(term => new ContextSegment(term));
            	        val =  new MultiSegment(inner, 0, 1); 
            	    
            	// Parser/Phonix.g:280:5: ( NULL | PLUS )?
            	int alt23 = 3;
            	int LA23_0 = input.LA(1);

            	if ( (LA23_0 == NULL) )
            	{
            	    alt23 = 1;
            	}
            	else if ( (LA23_0 == PLUS) )
            	{
            	    alt23 = 2;
            	}
            	switch (alt23) 
            	{
            	    case 1 :
            	        // Parser/Phonix.g:281:9: NULL
            	        {
            	        	Match(input,NULL,FOLLOW_NULL_in_multiTerm1651); 
            	        	 val =  new MultiSegment(inner, 0, null); 

            	        }
            	        break;
            	    case 2 :
            	        // Parser/Phonix.g:282:9: PLUS
            	        {
            	        	Match(input,PLUS,FOLLOW_PLUS_in_multiTerm1663); 
            	        	 val =  new MultiSegment(inner, 1, null); 

            	        }
            	        break;

            	}


            }

        }

        catch (RecognitionException re) 
        {
            _parseError = true;
            Console.Error.WriteLine(String.Format(
                "{0} line {1}: Unexpected {2}",
                _currentFile, 
                re.Line,
                GetTokenErrorDisplay(re.Token))
            );
            Recover(input,re);
        }
        catch (ParseException parseEx)
        {
            // parse exceptions should propagate from their original source
            throw;
        }
        catch (PhonixException px)
        {
            IToken token = input.LT(-1);
            Console.Error.WriteLine(String.Format("{0} line {1}: {2}", _currentFile, token.Line, px.Message));
            _parseError = true;
        }
        catch (ArgumentNullException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        catch (NullReferenceException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        finally 
    	{
        }
        return val;
    }
    // $ANTLR end "multiTerm"


    // $ANTLR start "syllableDecl"
    // Parser/Phonix.g:287:1: syllableDecl : SYLLABLE ( paramList )? ( ONSET onsetDecl= syllableTermList )* ( NUCLEUS nucleusDecl= syllableTermList )+ ( CODA codaDecl= syllableTermList )* ;
    public void syllableDecl() // throws RecognitionException [1]
    {   
        List<List<IMatrixMatcher>> onsetDecl = default(List<List<IMatrixMatcher>>);

        List<List<IMatrixMatcher>> nucleusDecl = default(List<List<IMatrixMatcher>>);

        List<List<IMatrixMatcher>> codaDecl = default(List<List<IMatrixMatcher>>);

        ParamList paramList39 = default(ParamList);


         var syll = new SyllableBuilder(); 
        try 
    	{
            // Parser/Phonix.g:288:44: ( SYLLABLE ( paramList )? ( ONSET onsetDecl= syllableTermList )* ( NUCLEUS nucleusDecl= syllableTermList )+ ( CODA codaDecl= syllableTermList )* )
            // Parser/Phonix.g:289:5: SYLLABLE ( paramList )? ( ONSET onsetDecl= syllableTermList )* ( NUCLEUS nucleusDecl= syllableTermList )+ ( CODA codaDecl= syllableTermList )*
            {
            	Match(input,SYLLABLE,FOLLOW_SYLLABLE_in_syllableDecl1695); 
            	// Parser/Phonix.g:289:14: ( paramList )?
            	int alt24 = 2;
            	int LA24_0 = input.LA(1);

            	if ( (LA24_0 == LPAREN) )
            	{
            	    alt24 = 1;
            	}
            	switch (alt24) 
            	{
            	    case 1 :
            	        // Parser/Phonix.g:289:14: paramList
            	        {
            	        	PushFollow(FOLLOW_paramList_in_syllableDecl1697);
            	        	paramList39 = paramList();
            	        	state.followingStackPointer--;


            	        }
            	        break;

            	}

            	// Parser/Phonix.g:290:5: ( ONSET onsetDecl= syllableTermList )*
            	do 
            	{
            	    int alt25 = 2;
            	    int LA25_0 = input.LA(1);

            	    if ( (LA25_0 == ONSET) )
            	    {
            	        alt25 = 1;
            	    }


            	    switch (alt25) 
            		{
            			case 1 :
            			    // Parser/Phonix.g:290:6: ONSET onsetDecl= syllableTermList
            			    {
            			    	Match(input,ONSET,FOLLOW_ONSET_in_syllableDecl1705); 
            			    	PushFollow(FOLLOW_syllableTermList_in_syllableDecl1709);
            			    	onsetDecl = syllableTermList();
            			    	state.followingStackPointer--;

            			    	 onsetDecl.ForEach(list => syll.Onsets.Add(list)); 

            			    }
            			    break;

            			default:
            			    goto loop25;
            	    }
            	} while (true);

            	loop25:
            		;	// Stops C# compiler whining that label 'loop25' has no statements

            	// Parser/Phonix.g:291:5: ( NUCLEUS nucleusDecl= syllableTermList )+
            	int cnt26 = 0;
            	do 
            	{
            	    int alt26 = 2;
            	    int LA26_0 = input.LA(1);

            	    if ( (LA26_0 == NUCLEUS) )
            	    {
            	        alt26 = 1;
            	    }


            	    switch (alt26) 
            		{
            			case 1 :
            			    // Parser/Phonix.g:291:6: NUCLEUS nucleusDecl= syllableTermList
            			    {
            			    	Match(input,NUCLEUS,FOLLOW_NUCLEUS_in_syllableDecl1720); 
            			    	PushFollow(FOLLOW_syllableTermList_in_syllableDecl1724);
            			    	nucleusDecl = syllableTermList();
            			    	state.followingStackPointer--;

            			    	 nucleusDecl.ForEach(list => syll.Nuclei.Add(list)); 

            			    }
            			    break;

            			default:
            			    if ( cnt26 >= 1 ) goto loop26;
            		            EarlyExitException eee26 =
            		                new EarlyExitException(26, input);
            		            throw eee26;
            	    }
            	    cnt26++;
            	} while (true);

            	loop26:
            		;	// Stops C# compiler whining that label 'loop26' has no statements

            	// Parser/Phonix.g:292:5: ( CODA codaDecl= syllableTermList )*
            	do 
            	{
            	    int alt27 = 2;
            	    int LA27_0 = input.LA(1);

            	    if ( (LA27_0 == CODA) )
            	    {
            	        alt27 = 1;
            	    }


            	    switch (alt27) 
            		{
            			case 1 :
            			    // Parser/Phonix.g:292:6: CODA codaDecl= syllableTermList
            			    {
            			    	Match(input,CODA,FOLLOW_CODA_in_syllableDecl1735); 
            			    	PushFollow(FOLLOW_syllableTermList_in_syllableDecl1739);
            			    	codaDecl = syllableTermList();
            			    	state.followingStackPointer--;

            			    	 codaDecl.ForEach(list => syll.Codas.Add(list)); 

            			    }
            			    break;

            			default:
            			    goto loop27;
            	    }
            	} while (true);

            	loop27:
            		;	// Stops C# compiler whining that label 'loop27' has no statements

            	 Util.MakeAndAddSyllable(syll, paramList39, _phono.RuleSet); 

            }

        }

        catch (RecognitionException re) 
        {
            _parseError = true;
            Console.Error.WriteLine(String.Format(
                "{0} line {1}: Unexpected {2}",
                _currentFile, 
                re.Line,
                GetTokenErrorDisplay(re.Token))
            );
            Recover(input,re);
        }
        catch (ParseException parseEx)
        {
            // parse exceptions should propagate from their original source
            throw;
        }
        catch (PhonixException px)
        {
            IToken token = input.LT(-1);
            Console.Error.WriteLine(String.Format("{0} line {1}: {2}", _currentFile, token.Line, px.Message));
            _parseError = true;
        }
        catch (ArgumentNullException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        catch (NullReferenceException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        finally 
    	{
        }
        return ;
    }
    // $ANTLR end "syllableDecl"


    // $ANTLR start "syllableTermList"
    // Parser/Phonix.g:296:1: syllableTermList returns [List<List<IMatrixMatcher>> val] : ( matchTerm | optionalMatchTerm )+ ;
    public List<List<IMatrixMatcher>> syllableTermList() // throws RecognitionException [1]
    {   
        List<List<IMatrixMatcher>> val = default(List<List<IMatrixMatcher>>);

        IEnumerable<IMatrixMatcher> matchTerm40 = default(IEnumerable<IMatrixMatcher>);

        IEnumerable<IMatrixMatcher> optionalMatchTerm41 = default(IEnumerable<IMatrixMatcher>);


         val =  new List<List<IMatrixMatcher>>(); val.Add(new List<IMatrixMatcher>()); 
        try 
    	{
            // Parser/Phonix.g:297:89: ( ( matchTerm | optionalMatchTerm )+ )
            // Parser/Phonix.g:298:5: ( matchTerm | optionalMatchTerm )+
            {
            	// Parser/Phonix.g:298:5: ( matchTerm | optionalMatchTerm )+
            	int cnt28 = 0;
            	do 
            	{
            	    int alt28 = 3;
            	    int LA28_0 = input.LA(1);

            	    if ( (LA28_0 == LBRACE || (LA28_0 >= NUMBER && LA28_0 <= QSTR)) )
            	    {
            	        alt28 = 1;
            	    }
            	    else if ( (LA28_0 == LPAREN) )
            	    {
            	        alt28 = 2;
            	    }


            	    switch (alt28) 
            		{
            			case 1 :
            			    // Parser/Phonix.g:298:9: matchTerm
            			    {
            			    	PushFollow(FOLLOW_matchTerm_in_syllableTermList1778);
            			    	matchTerm40 = matchTerm();
            			    	state.followingStackPointer--;

            			    	 val.ForEach(list => list.AddRange(matchTerm40)); 

            			    }
            			    break;
            			case 2 :
            			    // Parser/Phonix.g:299:9: optionalMatchTerm
            			    {
            			    	PushFollow(FOLLOW_optionalMatchTerm_in_syllableTermList1790);
            			    	optionalMatchTerm41 = optionalMatchTerm();
            			    	state.followingStackPointer--;

            			    	 
            			    	            var newval = new List<List<IMatrixMatcher>>();
            			    	            // add without the optional match
            			    	            val.ForEach(list => newval.Add(list));
            			    	            // add with the optional match
            			    	            foreach (var list in val)
            			    	            {
            			    	                var newlist = new List<IMatrixMatcher>(list); 
            			    	                newlist.AddRange(optionalMatchTerm41); 
            			    	                newval.Add(newlist);
            			    	            }
            			    	            val =  newval;
            			    	        

            			    }
            			    break;

            			default:
            			    if ( cnt28 >= 1 ) goto loop28;
            		            EarlyExitException eee28 =
            		                new EarlyExitException(28, input);
            		            throw eee28;
            	    }
            	    cnt28++;
            	} while (true);

            	loop28:
            		;	// Stops C# compiler whining that label 'loop28' has no statements


            }

        }

        catch (RecognitionException re) 
        {
            _parseError = true;
            Console.Error.WriteLine(String.Format(
                "{0} line {1}: Unexpected {2}",
                _currentFile, 
                re.Line,
                GetTokenErrorDisplay(re.Token))
            );
            Recover(input,re);
        }
        catch (ParseException parseEx)
        {
            // parse exceptions should propagate from their original source
            throw;
        }
        catch (PhonixException px)
        {
            IToken token = input.LT(-1);
            Console.Error.WriteLine(String.Format("{0} line {1}: {2}", _currentFile, token.Line, px.Message));
            _parseError = true;
        }
        catch (ArgumentNullException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        catch (NullReferenceException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        finally 
    	{
        }
        return val;
    }
    // $ANTLR end "syllableTermList"


    // $ANTLR start "matrix"
    // Parser/Phonix.g:317:1: matrix returns [FeatureMatrix val] : LBRACE ( matrixElement )* RBRACE ;
    public FeatureMatrix matrix() // throws RecognitionException [1]
    {   
        FeatureMatrix val = default(FeatureMatrix);

        IEnumerable<object> matrixElement42 = default(IEnumerable<object>);


         var list = new List<object>(); 
        try 
    	{
            // Parser/Phonix.g:318:41: ( LBRACE ( matrixElement )* RBRACE )
            // Parser/Phonix.g:319:5: LBRACE ( matrixElement )* RBRACE
            {
            	Match(input,LBRACE,FOLLOW_LBRACE_in_matrix1827); 
            	// Parser/Phonix.g:320:5: ( matrixElement )*
            	do 
            	{
            	    int alt29 = 2;
            	    int LA29_0 = input.LA(1);

            	    if ( ((LA29_0 >= PLUS && LA29_0 <= NULL) || LA29_0 == LBRACE || LA29_0 == LPAREN || LA29_0 == LANGLE || LA29_0 == BOUNDARY || (LA29_0 >= NUMBER && LA29_0 <= QSTR)) )
            	    {
            	        alt29 = 1;
            	    }


            	    switch (alt29) 
            		{
            			case 1 :
            			    // Parser/Phonix.g:320:7: matrixElement
            			    {
            			    	PushFollow(FOLLOW_matrixElement_in_matrix1836);
            			    	matrixElement42 = matrixElement();
            			    	state.followingStackPointer--;

            			    	 list.AddRange(matrixElement42); 

            			    }
            			    break;

            			default:
            			    goto loop29;
            	    }
            	} while (true);

            	loop29:
            		;	// Stops C# compiler whining that label 'loop29' has no statements

            	Match(input,RBRACE,FOLLOW_RBRACE_in_matrix1848); 
            	 val =  SemanticContext.FeatureMatrix(list); 

            }

        }

        catch (RecognitionException re) 
        {
            _parseError = true;
            Console.Error.WriteLine(String.Format(
                "{0} line {1}: Unexpected {2}",
                _currentFile, 
                re.Line,
                GetTokenErrorDisplay(re.Token))
            );
            Recover(input,re);
        }
        catch (ParseException parseEx)
        {
            // parse exceptions should propagate from their original source
            throw;
        }
        catch (PhonixException px)
        {
            IToken token = input.LT(-1);
            Console.Error.WriteLine(String.Format("{0} line {1}: {2}", _currentFile, token.Line, px.Message));
            _parseError = true;
        }
        catch (ArgumentNullException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        catch (NullReferenceException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        finally 
    	{
        }
        return val;
    }
    // $ANTLR end "matrix"


    // $ANTLR start "matchableMatrix"
    // Parser/Phonix.g:325:1: matchableMatrix returns [IEnumerable<IMatchable> val] : LBRACE ( matrixElement )* RBRACE ;
    public IEnumerable<IMatchable> matchableMatrix() // throws RecognitionException [1]
    {   
        IEnumerable<IMatchable> val = default(IEnumerable<IMatchable>);

        IEnumerable<object> matrixElement43 = default(IEnumerable<object>);


         var list = new List<object>(); 
        try 
    	{
            // Parser/Phonix.g:326:41: ( LBRACE ( matrixElement )* RBRACE )
            // Parser/Phonix.g:327:5: LBRACE ( matrixElement )* RBRACE
            {
            	Match(input,LBRACE,FOLLOW_LBRACE_in_matchableMatrix1879); 
            	// Parser/Phonix.g:328:5: ( matrixElement )*
            	do 
            	{
            	    int alt30 = 2;
            	    int LA30_0 = input.LA(1);

            	    if ( ((LA30_0 >= PLUS && LA30_0 <= NULL) || LA30_0 == LBRACE || LA30_0 == LPAREN || LA30_0 == LANGLE || LA30_0 == BOUNDARY || (LA30_0 >= NUMBER && LA30_0 <= QSTR)) )
            	    {
            	        alt30 = 1;
            	    }


            	    switch (alt30) 
            		{
            			case 1 :
            			    // Parser/Phonix.g:328:7: matrixElement
            			    {
            			    	PushFollow(FOLLOW_matrixElement_in_matchableMatrix1888);
            			    	matrixElement43 = matrixElement();
            			    	state.followingStackPointer--;

            			    	 list.AddRange(matrixElement43); 

            			    }
            			    break;

            			default:
            			    goto loop30;
            	    }
            	} while (true);

            	loop30:
            		;	// Stops C# compiler whining that label 'loop30' has no statements

            	Match(input,RBRACE,FOLLOW_RBRACE_in_matchableMatrix1900); 
            	 val =  SemanticContext.MatchableMatrix(list); 

            }

        }

        catch (RecognitionException re) 
        {
            _parseError = true;
            Console.Error.WriteLine(String.Format(
                "{0} line {1}: Unexpected {2}",
                _currentFile, 
                re.Line,
                GetTokenErrorDisplay(re.Token))
            );
            Recover(input,re);
        }
        catch (ParseException parseEx)
        {
            // parse exceptions should propagate from their original source
            throw;
        }
        catch (PhonixException px)
        {
            IToken token = input.LT(-1);
            Console.Error.WriteLine(String.Format("{0} line {1}: {2}", _currentFile, token.Line, px.Message));
            _parseError = true;
        }
        catch (ArgumentNullException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        catch (NullReferenceException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        finally 
    	{
        }
        return val;
    }
    // $ANTLR end "matchableMatrix"


    // $ANTLR start "combinableMatrix"
    // Parser/Phonix.g:333:1: combinableMatrix returns [IEnumerable<ICombinable> val] : LBRACE ( matrixElement )* RBRACE ;
    public IEnumerable<ICombinable> combinableMatrix() // throws RecognitionException [1]
    {   
        IEnumerable<ICombinable> val = default(IEnumerable<ICombinable>);

        IEnumerable<object> matrixElement44 = default(IEnumerable<object>);


         var list = new List<object>(); 
        try 
    	{
            // Parser/Phonix.g:334:41: ( LBRACE ( matrixElement )* RBRACE )
            // Parser/Phonix.g:335:5: LBRACE ( matrixElement )* RBRACE
            {
            	Match(input,LBRACE,FOLLOW_LBRACE_in_combinableMatrix1931); 
            	// Parser/Phonix.g:336:5: ( matrixElement )*
            	do 
            	{
            	    int alt31 = 2;
            	    int LA31_0 = input.LA(1);

            	    if ( ((LA31_0 >= PLUS && LA31_0 <= NULL) || LA31_0 == LBRACE || LA31_0 == LPAREN || LA31_0 == LANGLE || LA31_0 == BOUNDARY || (LA31_0 >= NUMBER && LA31_0 <= QSTR)) )
            	    {
            	        alt31 = 1;
            	    }


            	    switch (alt31) 
            		{
            			case 1 :
            			    // Parser/Phonix.g:336:7: matrixElement
            			    {
            			    	PushFollow(FOLLOW_matrixElement_in_combinableMatrix1940);
            			    	matrixElement44 = matrixElement();
            			    	state.followingStackPointer--;

            			    	 list.AddRange(matrixElement44); 

            			    }
            			    break;

            			default:
            			    goto loop31;
            	    }
            	} while (true);

            	loop31:
            		;	// Stops C# compiler whining that label 'loop31' has no statements

            	Match(input,RBRACE,FOLLOW_RBRACE_in_combinableMatrix1952); 
            	 val =  SemanticContext.CombinableMatrix(list); 

            }

        }

        catch (RecognitionException re) 
        {
            _parseError = true;
            Console.Error.WriteLine(String.Format(
                "{0} line {1}: Unexpected {2}",
                _currentFile, 
                re.Line,
                GetTokenErrorDisplay(re.Token))
            );
            Recover(input,re);
        }
        catch (ParseException parseEx)
        {
            // parse exceptions should propagate from their original source
            throw;
        }
        catch (PhonixException px)
        {
            IToken token = input.LT(-1);
            Console.Error.WriteLine(String.Format("{0} line {1}: {2}", _currentFile, token.Line, px.Message));
            _parseError = true;
        }
        catch (ArgumentNullException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        catch (NullReferenceException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        finally 
    	{
        }
        return val;
    }
    // $ANTLR end "combinableMatrix"


    // $ANTLR start "matrixElement"
    // Parser/Phonix.g:343:1: matrixElement returns [IEnumerable<object> val] : ( matrixVal | featureValueGroup | symbolMatrix );
    public IEnumerable<object> matrixElement() // throws RecognitionException [1]
    {   
        IEnumerable<object> val = default(IEnumerable<object>);

        object matrixVal45 = default(object);

        IEnumerable<FeatureValue> featureValueGroup46 = default(IEnumerable<FeatureValue>);

        FeatureMatrix symbolMatrix47 = default(FeatureMatrix);


        try 
    	{
            // Parser/Phonix.g:343:48: ( matrixVal | featureValueGroup | symbolMatrix )
            int alt32 = 3;
            switch ( input.LA(1) ) 
            {
            case PLUS:
            case MINUS:
            case NULL:
            case LANGLE:
            case BOUNDARY:
            case NUMBER:
            case LABEL:
            case STR:
            case QSTR:
            	{
                alt32 = 1;
                }
                break;
            case LBRACE:
            	{
                alt32 = 2;
                }
                break;
            case LPAREN:
            	{
                alt32 = 3;
                }
                break;
            	default:
            	    NoViableAltException nvae_d32s0 =
            	        new NoViableAltException("", 32, 0, input);

            	    throw nvae_d32s0;
            }

            switch (alt32) 
            {
                case 1 :
                    // Parser/Phonix.g:344:9: matrixVal
                    {
                    	PushFollow(FOLLOW_matrixVal_in_matrixElement1985);
                    	matrixVal45 = matrixVal();
                    	state.followingStackPointer--;

                    	 val =  new object[] { matrixVal45 }; 

                    }
                    break;
                case 2 :
                    // Parser/Phonix.g:345:9: featureValueGroup
                    {
                    	PushFollow(FOLLOW_featureValueGroup_in_matrixElement2007);
                    	featureValueGroup46 = featureValueGroup();
                    	state.followingStackPointer--;

                    	 val =  featureValueGroup46.OfType<object>(); 

                    }
                    break;
                case 3 :
                    // Parser/Phonix.g:346:9: symbolMatrix
                    {
                    	PushFollow(FOLLOW_symbolMatrix_in_matrixElement2021);
                    	symbolMatrix47 = symbolMatrix();
                    	state.followingStackPointer--;

                    	 val =  symbolMatrix47.OfType<object>(); 

                    }
                    break;

            }
        }

        catch (RecognitionException re) 
        {
            _parseError = true;
            Console.Error.WriteLine(String.Format(
                "{0} line {1}: Unexpected {2}",
                _currentFile, 
                re.Line,
                GetTokenErrorDisplay(re.Token))
            );
            Recover(input,re);
        }
        catch (ParseException parseEx)
        {
            // parse exceptions should propagate from their original source
            throw;
        }
        catch (PhonixException px)
        {
            IToken token = input.LT(-1);
            Console.Error.WriteLine(String.Format("{0} line {1}: {2}", _currentFile, token.Line, px.Message));
            _parseError = true;
        }
        catch (ArgumentNullException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        catch (NullReferenceException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        finally 
    	{
        }
        return val;
    }
    // $ANTLR end "matrixElement"


    // $ANTLR start "symbolMatrix"
    // Parser/Phonix.g:349:1: symbolMatrix returns [FeatureMatrix val] : LPAREN symbolStr RPAREN ;
    public FeatureMatrix symbolMatrix() // throws RecognitionException [1]
    {   
        FeatureMatrix val = default(FeatureMatrix);

        List<Symbol> symbolStr48 = default(List<Symbol>);


        try 
    	{
            // Parser/Phonix.g:349:41: ( LPAREN symbolStr RPAREN )
            // Parser/Phonix.g:350:5: LPAREN symbolStr RPAREN
            {
            	Match(input,LPAREN,FOLLOW_LPAREN_in_symbolMatrix2050); 
            	PushFollow(FOLLOW_symbolStr_in_symbolMatrix2052);
            	symbolStr48 = symbolStr();
            	state.followingStackPointer--;

            	Match(input,RPAREN,FOLLOW_RPAREN_in_symbolMatrix2054); 
            	 val =  GetSingleSymbol(symbolStr48); 

            }

        }

        catch (RecognitionException re) 
        {
            _parseError = true;
            Console.Error.WriteLine(String.Format(
                "{0} line {1}: Unexpected {2}",
                _currentFile, 
                re.Line,
                GetTokenErrorDisplay(re.Token))
            );
            Recover(input,re);
        }
        catch (ParseException parseEx)
        {
            // parse exceptions should propagate from their original source
            throw;
        }
        catch (PhonixException px)
        {
            IToken token = input.LT(-1);
            Console.Error.WriteLine(String.Format("{0} line {1}: {2}", _currentFile, token.Line, px.Message));
            _parseError = true;
        }
        catch (ArgumentNullException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        catch (NullReferenceException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        finally 
    	{
        }
        return val;
    }
    // $ANTLR end "symbolMatrix"


    // $ANTLR start "matrixVal"
    // Parser/Phonix.g:354:1: matrixVal returns [object val] : ( scalarVal | scalarCmp | scalarOp | binaryVal | bareVal | nullVal | variableVal | tierVal );
    public object matrixVal() // throws RecognitionException [1]
    {   
        object val = default(object);

        FeatureValue scalarVal49 = default(FeatureValue);

        IMatchable scalarCmp50 = default(IMatchable);

        ICombinable scalarOp51 = default(ICombinable);

        FeatureValue binaryVal52 = default(FeatureValue);

        IMatchable bareVal53 = default(IMatchable);

        IFeatureValue nullVal54 = default(IFeatureValue);

        IFeatureValue variableVal55 = default(IFeatureValue);

        IMatchable tierVal56 = default(IMatchable);


        try 
    	{
            // Parser/Phonix.g:354:31: ( scalarVal | scalarCmp | scalarOp | binaryVal | bareVal | nullVal | variableVal | tierVal )
            int alt33 = 8;
            alt33 = dfa33.Predict(input);
            switch (alt33) 
            {
                case 1 :
                    // Parser/Phonix.g:355:9: scalarVal
                    {
                    	PushFollow(FOLLOW_scalarVal_in_matrixVal2084);
                    	scalarVal49 = scalarVal();
                    	state.followingStackPointer--;

                    	 val =  scalarVal49; 

                    }
                    break;
                case 2 :
                    // Parser/Phonix.g:356:9: scalarCmp
                    {
                    	PushFollow(FOLLOW_scalarCmp_in_matrixVal2098);
                    	scalarCmp50 = scalarCmp();
                    	state.followingStackPointer--;

                    	 val =  scalarCmp50; 

                    }
                    break;
                case 3 :
                    // Parser/Phonix.g:357:9: scalarOp
                    {
                    	PushFollow(FOLLOW_scalarOp_in_matrixVal2112);
                    	scalarOp51 = scalarOp();
                    	state.followingStackPointer--;

                    	 val =  scalarOp51; 

                    }
                    break;
                case 4 :
                    // Parser/Phonix.g:358:9: binaryVal
                    {
                    	PushFollow(FOLLOW_binaryVal_in_matrixVal2127);
                    	binaryVal52 = binaryVal();
                    	state.followingStackPointer--;

                    	 val =  binaryVal52; 

                    }
                    break;
                case 5 :
                    // Parser/Phonix.g:359:9: bareVal
                    {
                    	PushFollow(FOLLOW_bareVal_in_matrixVal2141);
                    	bareVal53 = bareVal();
                    	state.followingStackPointer--;

                    	 val =  bareVal53; 

                    }
                    break;
                case 6 :
                    // Parser/Phonix.g:360:9: nullVal
                    {
                    	PushFollow(FOLLOW_nullVal_in_matrixVal2157);
                    	nullVal54 = nullVal();
                    	state.followingStackPointer--;

                    	 val =  nullVal54; 

                    }
                    break;
                case 7 :
                    // Parser/Phonix.g:361:9: variableVal
                    {
                    	PushFollow(FOLLOW_variableVal_in_matrixVal2173);
                    	variableVal55 = variableVal();
                    	state.followingStackPointer--;

                    	 val =  variableVal55; 

                    }
                    break;
                case 8 :
                    // Parser/Phonix.g:362:9: tierVal
                    {
                    	PushFollow(FOLLOW_tierVal_in_matrixVal2185);
                    	tierVal56 = tierVal();
                    	state.followingStackPointer--;

                    	 val =  tierVal56; 

                    }
                    break;

            }
        }

        catch (RecognitionException re) 
        {
            _parseError = true;
            Console.Error.WriteLine(String.Format(
                "{0} line {1}: Unexpected {2}",
                _currentFile, 
                re.Line,
                GetTokenErrorDisplay(re.Token))
            );
            Recover(input,re);
        }
        catch (ParseException parseEx)
        {
            // parse exceptions should propagate from their original source
            throw;
        }
        catch (PhonixException px)
        {
            IToken token = input.LT(-1);
            Console.Error.WriteLine(String.Format("{0} line {1}: {2}", _currentFile, token.Line, px.Message));
            _parseError = true;
        }
        catch (ArgumentNullException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        catch (NullReferenceException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        finally 
    	{
        }
        return val;
    }
    // $ANTLR end "matrixVal"


    // $ANTLR start "scalarVal"
    // Parser/Phonix.g:365:1: scalarVal returns [FeatureValue val] : scalarFeature EQ NUMBER ;
    public FeatureValue scalarVal() // throws RecognitionException [1]
    {   
        FeatureValue val = default(FeatureValue);

        IToken NUMBER58 = null;
        ScalarFeature scalarFeature57 = default(ScalarFeature);


        try 
    	{
            // Parser/Phonix.g:365:37: ( scalarFeature EQ NUMBER )
            // Parser/Phonix.g:366:5: scalarFeature EQ NUMBER
            {
            	PushFollow(FOLLOW_scalarFeature_in_scalarVal2212);
            	scalarFeature57 = scalarFeature();
            	state.followingStackPointer--;

            	Match(input,EQ,FOLLOW_EQ_in_scalarVal2214); 
            	NUMBER58=(IToken)Match(input,NUMBER,FOLLOW_NUMBER_in_scalarVal2216); 
            	 val =  scalarFeature57.Value(Int32.Parse(((NUMBER58 != null) ? NUMBER58.Text : null))); 

            }

        }

        catch (RecognitionException re) 
        {
            _parseError = true;
            Console.Error.WriteLine(String.Format(
                "{0} line {1}: Unexpected {2}",
                _currentFile, 
                re.Line,
                GetTokenErrorDisplay(re.Token))
            );
            Recover(input,re);
        }
        catch (ParseException parseEx)
        {
            // parse exceptions should propagate from their original source
            throw;
        }
        catch (PhonixException px)
        {
            IToken token = input.LT(-1);
            Console.Error.WriteLine(String.Format("{0} line {1}: {2}", _currentFile, token.Line, px.Message));
            _parseError = true;
        }
        catch (ArgumentNullException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        catch (NullReferenceException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        finally 
    	{
        }
        return val;
    }
    // $ANTLR end "scalarVal"


    // $ANTLR start "scalarCmp"
    // Parser/Phonix.g:369:1: scalarCmp returns [IMatchable val] : ( scalarFeature LANGLE RANGLE NUMBER | scalarFeature LANGLE NUMBER | scalarFeature LANGLE EQ NUMBER | scalarFeature RANGLE NUMBER | scalarFeature RANGLE EQ NUMBER );
    public IMatchable scalarCmp() // throws RecognitionException [1]
    {   
        IMatchable val = default(IMatchable);

        IToken NUMBER60 = null;
        IToken NUMBER62 = null;
        IToken NUMBER64 = null;
        IToken NUMBER66 = null;
        IToken NUMBER68 = null;
        ScalarFeature scalarFeature59 = default(ScalarFeature);

        ScalarFeature scalarFeature61 = default(ScalarFeature);

        ScalarFeature scalarFeature63 = default(ScalarFeature);

        ScalarFeature scalarFeature65 = default(ScalarFeature);

        ScalarFeature scalarFeature67 = default(ScalarFeature);


        try 
    	{
            // Parser/Phonix.g:369:35: ( scalarFeature LANGLE RANGLE NUMBER | scalarFeature LANGLE NUMBER | scalarFeature LANGLE EQ NUMBER | scalarFeature RANGLE NUMBER | scalarFeature RANGLE EQ NUMBER )
            int alt34 = 5;
            alt34 = dfa34.Predict(input);
            switch (alt34) 
            {
                case 1 :
                    // Parser/Phonix.g:370:9: scalarFeature LANGLE RANGLE NUMBER
                    {
                    	PushFollow(FOLLOW_scalarFeature_in_scalarCmp2242);
                    	scalarFeature59 = scalarFeature();
                    	state.followingStackPointer--;

                    	Match(input,LANGLE,FOLLOW_LANGLE_in_scalarCmp2244); 
                    	Match(input,RANGLE,FOLLOW_RANGLE_in_scalarCmp2246); 
                    	NUMBER60=(IToken)Match(input,NUMBER,FOLLOW_NUMBER_in_scalarCmp2248); 
                    	 val =  scalarFeature59.NotEqual(Int32.Parse(((NUMBER60 != null) ? NUMBER60.Text : null))); 

                    }
                    break;
                case 2 :
                    // Parser/Phonix.g:371:9: scalarFeature LANGLE NUMBER
                    {
                    	PushFollow(FOLLOW_scalarFeature_in_scalarCmp2260);
                    	scalarFeature61 = scalarFeature();
                    	state.followingStackPointer--;

                    	Match(input,LANGLE,FOLLOW_LANGLE_in_scalarCmp2262); 
                    	NUMBER62=(IToken)Match(input,NUMBER,FOLLOW_NUMBER_in_scalarCmp2264); 
                    	 val =  scalarFeature61.LessThan(Int32.Parse(((NUMBER62 != null) ? NUMBER62.Text : null))); 

                    }
                    break;
                case 3 :
                    // Parser/Phonix.g:372:9: scalarFeature LANGLE EQ NUMBER
                    {
                    	PushFollow(FOLLOW_scalarFeature_in_scalarCmp2276);
                    	scalarFeature63 = scalarFeature();
                    	state.followingStackPointer--;

                    	Match(input,LANGLE,FOLLOW_LANGLE_in_scalarCmp2278); 
                    	Match(input,EQ,FOLLOW_EQ_in_scalarCmp2280); 
                    	NUMBER64=(IToken)Match(input,NUMBER,FOLLOW_NUMBER_in_scalarCmp2282); 
                    	 val =  scalarFeature63.LessThanOrEqual(Int32.Parse(((NUMBER64 != null) ? NUMBER64.Text : null))); 

                    }
                    break;
                case 4 :
                    // Parser/Phonix.g:373:9: scalarFeature RANGLE NUMBER
                    {
                    	PushFollow(FOLLOW_scalarFeature_in_scalarCmp2294);
                    	scalarFeature65 = scalarFeature();
                    	state.followingStackPointer--;

                    	Match(input,RANGLE,FOLLOW_RANGLE_in_scalarCmp2296); 
                    	NUMBER66=(IToken)Match(input,NUMBER,FOLLOW_NUMBER_in_scalarCmp2298); 
                    	 val =  scalarFeature65.GreaterThan(Int32.Parse(((NUMBER66 != null) ? NUMBER66.Text : null))); 

                    }
                    break;
                case 5 :
                    // Parser/Phonix.g:374:9: scalarFeature RANGLE EQ NUMBER
                    {
                    	PushFollow(FOLLOW_scalarFeature_in_scalarCmp2310);
                    	scalarFeature67 = scalarFeature();
                    	state.followingStackPointer--;

                    	Match(input,RANGLE,FOLLOW_RANGLE_in_scalarCmp2312); 
                    	Match(input,EQ,FOLLOW_EQ_in_scalarCmp2314); 
                    	NUMBER68=(IToken)Match(input,NUMBER,FOLLOW_NUMBER_in_scalarCmp2316); 
                    	 val =  scalarFeature67.GreaterThanOrEqual(Int32.Parse(((NUMBER68 != null) ? NUMBER68.Text : null))); 

                    }
                    break;

            }
        }

        catch (RecognitionException re) 
        {
            _parseError = true;
            Console.Error.WriteLine(String.Format(
                "{0} line {1}: Unexpected {2}",
                _currentFile, 
                re.Line,
                GetTokenErrorDisplay(re.Token))
            );
            Recover(input,re);
        }
        catch (ParseException parseEx)
        {
            // parse exceptions should propagate from their original source
            throw;
        }
        catch (PhonixException px)
        {
            IToken token = input.LT(-1);
            Console.Error.WriteLine(String.Format("{0} line {1}: {2}", _currentFile, token.Line, px.Message));
            _parseError = true;
        }
        catch (ArgumentNullException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        catch (NullReferenceException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        finally 
    	{
        }
        return val;
    }
    // $ANTLR end "scalarCmp"


    // $ANTLR start "scalarOp"
    // Parser/Phonix.g:377:1: scalarOp returns [ICombinable val] : ( scalarFeature EQ PLUS NUMBER | scalarFeature EQ MINUS NUMBER );
    public ICombinable scalarOp() // throws RecognitionException [1]
    {   
        ICombinable val = default(ICombinable);

        IToken NUMBER70 = null;
        IToken NUMBER72 = null;
        ScalarFeature scalarFeature69 = default(ScalarFeature);

        ScalarFeature scalarFeature71 = default(ScalarFeature);


        try 
    	{
            // Parser/Phonix.g:377:35: ( scalarFeature EQ PLUS NUMBER | scalarFeature EQ MINUS NUMBER )
            int alt35 = 2;
            switch ( input.LA(1) ) 
            {
            case STR:
            	{
                int LA35_1 = input.LA(2);

                if ( (LA35_1 == EQ) )
                {
                    int LA35_5 = input.LA(3);

                    if ( (LA35_5 == MINUS) )
                    {
                        alt35 = 2;
                    }
                    else if ( (LA35_5 == PLUS) )
                    {
                        alt35 = 1;
                    }
                    else 
                    {
                        NoViableAltException nvae_d35s5 =
                            new NoViableAltException("", 35, 5, input);

                        throw nvae_d35s5;
                    }
                }
                else 
                {
                    NoViableAltException nvae_d35s1 =
                        new NoViableAltException("", 35, 1, input);

                    throw nvae_d35s1;
                }
                }
                break;
            case QSTR:
            	{
                int LA35_2 = input.LA(2);

                if ( (LA35_2 == EQ) )
                {
                    int LA35_5 = input.LA(3);

                    if ( (LA35_5 == MINUS) )
                    {
                        alt35 = 2;
                    }
                    else if ( (LA35_5 == PLUS) )
                    {
                        alt35 = 1;
                    }
                    else 
                    {
                        NoViableAltException nvae_d35s5 =
                            new NoViableAltException("", 35, 5, input);

                        throw nvae_d35s5;
                    }
                }
                else 
                {
                    NoViableAltException nvae_d35s2 =
                        new NoViableAltException("", 35, 2, input);

                    throw nvae_d35s2;
                }
                }
                break;
            case LABEL:
            	{
                int LA35_3 = input.LA(2);

                if ( (LA35_3 == EQ) )
                {
                    int LA35_5 = input.LA(3);

                    if ( (LA35_5 == MINUS) )
                    {
                        alt35 = 2;
                    }
                    else if ( (LA35_5 == PLUS) )
                    {
                        alt35 = 1;
                    }
                    else 
                    {
                        NoViableAltException nvae_d35s5 =
                            new NoViableAltException("", 35, 5, input);

                        throw nvae_d35s5;
                    }
                }
                else 
                {
                    NoViableAltException nvae_d35s3 =
                        new NoViableAltException("", 35, 3, input);

                    throw nvae_d35s3;
                }
                }
                break;
            case NUMBER:
            	{
                int LA35_4 = input.LA(2);

                if ( (LA35_4 == EQ) )
                {
                    int LA35_5 = input.LA(3);

                    if ( (LA35_5 == MINUS) )
                    {
                        alt35 = 2;
                    }
                    else if ( (LA35_5 == PLUS) )
                    {
                        alt35 = 1;
                    }
                    else 
                    {
                        NoViableAltException nvae_d35s5 =
                            new NoViableAltException("", 35, 5, input);

                        throw nvae_d35s5;
                    }
                }
                else 
                {
                    NoViableAltException nvae_d35s4 =
                        new NoViableAltException("", 35, 4, input);

                    throw nvae_d35s4;
                }
                }
                break;
            	default:
            	    NoViableAltException nvae_d35s0 =
            	        new NoViableAltException("", 35, 0, input);

            	    throw nvae_d35s0;
            }

            switch (alt35) 
            {
                case 1 :
                    // Parser/Phonix.g:378:9: scalarFeature EQ PLUS NUMBER
                    {
                    	PushFollow(FOLLOW_scalarFeature_in_scalarOp2342);
                    	scalarFeature69 = scalarFeature();
                    	state.followingStackPointer--;

                    	Match(input,EQ,FOLLOW_EQ_in_scalarOp2344); 
                    	Match(input,PLUS,FOLLOW_PLUS_in_scalarOp2346); 
                    	NUMBER70=(IToken)Match(input,NUMBER,FOLLOW_NUMBER_in_scalarOp2348); 
                    	 val =  scalarFeature69.Add(Int32.Parse(((NUMBER70 != null) ? NUMBER70.Text : null))); 

                    }
                    break;
                case 2 :
                    // Parser/Phonix.g:379:9: scalarFeature EQ MINUS NUMBER
                    {
                    	PushFollow(FOLLOW_scalarFeature_in_scalarOp2360);
                    	scalarFeature71 = scalarFeature();
                    	state.followingStackPointer--;

                    	Match(input,EQ,FOLLOW_EQ_in_scalarOp2362); 
                    	Match(input,MINUS,FOLLOW_MINUS_in_scalarOp2364); 
                    	NUMBER72=(IToken)Match(input,NUMBER,FOLLOW_NUMBER_in_scalarOp2366); 
                    	 val =  scalarFeature71.Subtract(Int32.Parse(((NUMBER72 != null) ? NUMBER72.Text : null))); 

                    }
                    break;

            }
        }

        catch (RecognitionException re) 
        {
            _parseError = true;
            Console.Error.WriteLine(String.Format(
                "{0} line {1}: Unexpected {2}",
                _currentFile, 
                re.Line,
                GetTokenErrorDisplay(re.Token))
            );
            Recover(input,re);
        }
        catch (ParseException parseEx)
        {
            // parse exceptions should propagate from their original source
            throw;
        }
        catch (PhonixException px)
        {
            IToken token = input.LT(-1);
            Console.Error.WriteLine(String.Format("{0} line {1}: {2}", _currentFile, token.Line, px.Message));
            _parseError = true;
        }
        catch (ArgumentNullException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        catch (NullReferenceException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        finally 
    	{
        }
        return val;
    }
    // $ANTLR end "scalarOp"


    // $ANTLR start "binaryVal"
    // Parser/Phonix.g:382:1: binaryVal returns [FeatureValue val] : ( ( PLUS binaryFeature ) | ( MINUS binaryFeature ) );
    public FeatureValue binaryVal() // throws RecognitionException [1]
    {   
        FeatureValue val = default(FeatureValue);

        BinaryFeature binaryFeature73 = default(BinaryFeature);

        BinaryFeature binaryFeature74 = default(BinaryFeature);


        try 
    	{
            // Parser/Phonix.g:382:37: ( ( PLUS binaryFeature ) | ( MINUS binaryFeature ) )
            int alt36 = 2;
            int LA36_0 = input.LA(1);

            if ( (LA36_0 == PLUS) )
            {
                alt36 = 1;
            }
            else if ( (LA36_0 == MINUS) )
            {
                alt36 = 2;
            }
            else 
            {
                NoViableAltException nvae_d36s0 =
                    new NoViableAltException("", 36, 0, input);

                throw nvae_d36s0;
            }
            switch (alt36) 
            {
                case 1 :
                    // Parser/Phonix.g:383:9: ( PLUS binaryFeature )
                    {
                    	// Parser/Phonix.g:383:9: ( PLUS binaryFeature )
                    	// Parser/Phonix.g:383:10: PLUS binaryFeature
                    	{
                    		Match(input,PLUS,FOLLOW_PLUS_in_binaryVal2394); 
                    		PushFollow(FOLLOW_binaryFeature_in_binaryVal2396);
                    		binaryFeature73 = binaryFeature();
                    		state.followingStackPointer--;


                    	}

                    	 val =  binaryFeature73.PlusValue; 

                    }
                    break;
                case 2 :
                    // Parser/Phonix.g:384:9: ( MINUS binaryFeature )
                    {
                    	// Parser/Phonix.g:384:9: ( MINUS binaryFeature )
                    	// Parser/Phonix.g:384:10: MINUS binaryFeature
                    	{
                    		Match(input,MINUS,FOLLOW_MINUS_in_binaryVal2410); 
                    		PushFollow(FOLLOW_binaryFeature_in_binaryVal2412);
                    		binaryFeature74 = binaryFeature();
                    		state.followingStackPointer--;


                    	}

                    	 val =  binaryFeature74.MinusValue; 

                    }
                    break;

            }
        }

        catch (RecognitionException re) 
        {
            _parseError = true;
            Console.Error.WriteLine(String.Format(
                "{0} line {1}: Unexpected {2}",
                _currentFile, 
                re.Line,
                GetTokenErrorDisplay(re.Token))
            );
            Recover(input,re);
        }
        catch (ParseException parseEx)
        {
            // parse exceptions should propagate from their original source
            throw;
        }
        catch (PhonixException px)
        {
            IToken token = input.LT(-1);
            Console.Error.WriteLine(String.Format("{0} line {1}: {2}", _currentFile, token.Line, px.Message));
            _parseError = true;
        }
        catch (ArgumentNullException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        catch (NullReferenceException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        finally 
    	{
        }
        return val;
    }
    // $ANTLR end "binaryVal"


    // $ANTLR start "unaryVal"
    // Parser/Phonix.g:387:1: unaryVal returns [FeatureValue val] : unaryFeature ;
    public FeatureValue unaryVal() // throws RecognitionException [1]
    {   
        FeatureValue val = default(FeatureValue);

        UnaryFeature unaryFeature75 = default(UnaryFeature);


        try 
    	{
            // Parser/Phonix.g:387:36: ( unaryFeature )
            // Parser/Phonix.g:388:5: unaryFeature
            {
            	PushFollow(FOLLOW_unaryFeature_in_unaryVal2436);
            	unaryFeature75 = unaryFeature();
            	state.followingStackPointer--;

            	 val =  unaryFeature75.Value; 

            }

        }

        catch (RecognitionException re) 
        {
            _parseError = true;
            Console.Error.WriteLine(String.Format(
                "{0} line {1}: Unexpected {2}",
                _currentFile, 
                re.Line,
                GetTokenErrorDisplay(re.Token))
            );
            Recover(input,re);
        }
        catch (ParseException parseEx)
        {
            // parse exceptions should propagate from their original source
            throw;
        }
        catch (PhonixException px)
        {
            IToken token = input.LT(-1);
            Console.Error.WriteLine(String.Format("{0} line {1}: {2}", _currentFile, token.Line, px.Message));
            _parseError = true;
        }
        catch (ArgumentNullException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        catch (NullReferenceException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        finally 
    	{
        }
        return val;
    }
    // $ANTLR end "unaryVal"


    // $ANTLR start "nullVal"
    // Parser/Phonix.g:390:1: nullVal returns [IFeatureValue val] : NULL feature ;
    public IFeatureValue nullVal() // throws RecognitionException [1]
    {   
        IFeatureValue val = default(IFeatureValue);

        Feature feature76 = default(Feature);


        try 
    	{
            // Parser/Phonix.g:390:36: ( NULL feature )
            // Parser/Phonix.g:391:9: NULL feature
            {
            	Match(input,NULL,FOLLOW_NULL_in_nullVal2457); 
            	PushFollow(FOLLOW_feature_in_nullVal2459);
            	feature76 = feature();
            	state.followingStackPointer--;

            	 val =  feature76.NullValue; 

            }

        }

        catch (RecognitionException re) 
        {
            _parseError = true;
            Console.Error.WriteLine(String.Format(
                "{0} line {1}: Unexpected {2}",
                _currentFile, 
                re.Line,
                GetTokenErrorDisplay(re.Token))
            );
            Recover(input,re);
        }
        catch (ParseException parseEx)
        {
            // parse exceptions should propagate from their original source
            throw;
        }
        catch (PhonixException px)
        {
            IToken token = input.LT(-1);
            Console.Error.WriteLine(String.Format("{0} line {1}: {2}", _currentFile, token.Line, px.Message));
            _parseError = true;
        }
        catch (ArgumentNullException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        catch (NullReferenceException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        finally 
    	{
        }
        return val;
    }
    // $ANTLR end "nullVal"


    // $ANTLR start "variableVal"
    // Parser/Phonix.g:393:1: variableVal returns [IFeatureValue val] : '$' feature ;
    public IFeatureValue variableVal() // throws RecognitionException [1]
    {   
        IFeatureValue val = default(IFeatureValue);

        Feature feature77 = default(Feature);


        try 
    	{
            // Parser/Phonix.g:393:40: ( '$' feature )
            // Parser/Phonix.g:394:5: '$' feature
            {
            	Match(input,BOUNDARY,FOLLOW_BOUNDARY_in_variableVal2477); 
            	PushFollow(FOLLOW_feature_in_variableVal2479);
            	feature77 = feature();
            	state.followingStackPointer--;

            	 val =  feature77.VariableValue; 

            }

        }

        catch (RecognitionException re) 
        {
            _parseError = true;
            Console.Error.WriteLine(String.Format(
                "{0} line {1}: Unexpected {2}",
                _currentFile, 
                re.Line,
                GetTokenErrorDisplay(re.Token))
            );
            Recover(input,re);
        }
        catch (ParseException parseEx)
        {
            // parse exceptions should propagate from their original source
            throw;
        }
        catch (PhonixException px)
        {
            IToken token = input.LT(-1);
            Console.Error.WriteLine(String.Format("{0} line {1}: {2}", _currentFile, token.Line, px.Message));
            _parseError = true;
        }
        catch (ArgumentNullException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        catch (NullReferenceException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        finally 
    	{
        }
        return val;
    }
    // $ANTLR end "variableVal"


    // $ANTLR start "bareVal"
    // Parser/Phonix.g:399:1: bareVal returns [IMatchable val] : feature ;
    public IMatchable bareVal() // throws RecognitionException [1]
    {   
        IMatchable val = default(IMatchable);

        Feature feature78 = default(Feature);


        try 
    	{
            // Parser/Phonix.g:399:33: ( feature )
            // Parser/Phonix.g:400:5: feature
            {
            	PushFollow(FOLLOW_feature_in_bareVal2498);
            	feature78 = feature();
            	state.followingStackPointer--;


            	        if (feature78 is NodeFeature) val =  (feature78 as NodeFeature).ExistsValue;
            	        else if (feature78 is UnaryFeature) val =  (feature78 as UnaryFeature).Value;
            	        else throw new FeatureTypeException(feature78.Name, "unary or node");
            	    

            }

        }

        catch (RecognitionException re) 
        {
            _parseError = true;
            Console.Error.WriteLine(String.Format(
                "{0} line {1}: Unexpected {2}",
                _currentFile, 
                re.Line,
                GetTokenErrorDisplay(re.Token))
            );
            Recover(input,re);
        }
        catch (ParseException parseEx)
        {
            // parse exceptions should propagate from their original source
            throw;
        }
        catch (PhonixException px)
        {
            IToken token = input.LT(-1);
            Console.Error.WriteLine(String.Format("{0} line {1}: {2}", _currentFile, token.Line, px.Message));
            _parseError = true;
        }
        catch (ArgumentNullException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        catch (NullReferenceException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        finally 
    	{
        }
        return val;
    }
    // $ANTLR end "bareVal"


    // $ANTLR start "tierVal"
    // Parser/Phonix.g:408:1: tierVal returns [IMatchable val] : LANGLE ( NULL )? ( SYLLABLE | ONSET | NUCLEUS | CODA | str ) RANGLE ;
    public IMatchable tierVal() // throws RecognitionException [1]
    {   
        IMatchable val = default(IMatchable);

        string str79 = default(string);


         bool nulled = false; 
        try 
    	{
            // Parser/Phonix.g:409:31: ( LANGLE ( NULL )? ( SYLLABLE | ONSET | NUCLEUS | CODA | str ) RANGLE )
            // Parser/Phonix.g:410:5: LANGLE ( NULL )? ( SYLLABLE | ONSET | NUCLEUS | CODA | str ) RANGLE
            {
            	Match(input,LANGLE,FOLLOW_LANGLE_in_tierVal2530); 
            	// Parser/Phonix.g:411:5: ( NULL )?
            	int alt37 = 2;
            	int LA37_0 = input.LA(1);

            	if ( (LA37_0 == NULL) )
            	{
            	    alt37 = 1;
            	}
            	switch (alt37) 
            	{
            	    case 1 :
            	        // Parser/Phonix.g:411:6: NULL
            	        {
            	        	Match(input,NULL,FOLLOW_NULL_in_tierVal2538); 
            	        	 nulled = true; 

            	        }
            	        break;

            	}

            	// Parser/Phonix.g:412:5: ( SYLLABLE | ONSET | NUCLEUS | CODA | str )
            	int alt38 = 5;
            	switch ( input.LA(1) ) 
            	{
            	case SYLLABLE:
            		{
            	    alt38 = 1;
            	    }
            	    break;
            	case ONSET:
            		{
            	    alt38 = 2;
            	    }
            	    break;
            	case NUCLEUS:
            		{
            	    alt38 = 3;
            	    }
            	    break;
            	case CODA:
            		{
            	    alt38 = 4;
            	    }
            	    break;
            	case NUMBER:
            	case LABEL:
            	case STR:
            	case QSTR:
            		{
            	    alt38 = 5;
            	    }
            	    break;
            		default:
            		    NoViableAltException nvae_d38s0 =
            		        new NoViableAltException("", 38, 0, input);

            		    throw nvae_d38s0;
            	}

            	switch (alt38) 
            	{
            	    case 1 :
            	        // Parser/Phonix.g:413:9: SYLLABLE
            	        {
            	        	Match(input,SYLLABLE,FOLLOW_SYLLABLE_in_tierVal2558); 
            	        	 val =  nulled ? Tier.Syllable.NoAncestorMatcher : Tier.Syllable.AncestorMatcher; 

            	        }
            	        break;
            	    case 2 :
            	        // Parser/Phonix.g:414:9: ONSET
            	        {
            	        	Match(input,ONSET,FOLLOW_ONSET_in_tierVal2573); 
            	        	 val =  nulled ? Tier.Onset.NoAncestorMatcher : Tier.Onset.AncestorMatcher; 

            	        }
            	        break;
            	    case 3 :
            	        // Parser/Phonix.g:415:9: NUCLEUS
            	        {
            	        	Match(input,NUCLEUS,FOLLOW_NUCLEUS_in_tierVal2591); 
            	        	 val =  nulled ? Tier.Nucleus.NoAncestorMatcher : Tier.Nucleus.AncestorMatcher; 

            	        }
            	        break;
            	    case 4 :
            	        // Parser/Phonix.g:416:9: CODA
            	        {
            	        	Match(input,CODA,FOLLOW_CODA_in_tierVal2607); 
            	        	 val =  nulled ? Tier.Coda.NoAncestorMatcher : Tier.Coda.AncestorMatcher; 

            	        }
            	        break;
            	    case 5 :
            	        // Parser/Phonix.g:417:9: str
            	        {
            	        	PushFollow(FOLLOW_str_in_tierVal2626);
            	        	str79 = str();
            	        	state.followingStackPointer--;

            	        	 throw new TierNameException(str79); 

            	        }
            	        break;

            	}

            	Match(input,RANGLE,FOLLOW_RANGLE_in_tierVal2648); 

            }

        }

        catch (RecognitionException re) 
        {
            _parseError = true;
            Console.Error.WriteLine(String.Format(
                "{0} line {1}: Unexpected {2}",
                _currentFile, 
                re.Line,
                GetTokenErrorDisplay(re.Token))
            );
            Recover(input,re);
        }
        catch (ParseException parseEx)
        {
            // parse exceptions should propagate from their original source
            throw;
        }
        catch (PhonixException px)
        {
            IToken token = input.LT(-1);
            Console.Error.WriteLine(String.Format("{0} line {1}: {2}", _currentFile, token.Line, px.Message));
            _parseError = true;
        }
        catch (ArgumentNullException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        catch (NullReferenceException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        finally 
    	{
        }
        return val;
    }
    // $ANTLR end "tierVal"


    // $ANTLR start "paramList"
    // Parser/Phonix.g:424:1: paramList returns [ParamList val] : LPAREN ( param )* RPAREN ;
    public ParamList paramList() // throws RecognitionException [1]
    {   
        ParamList val = default(ParamList);

        PhonixParser.param_return param80 = default(PhonixParser.param_return);


         val =  new ParamList(); 
        try 
    	{
            // Parser/Phonix.g:425:34: ( LPAREN ( param )* RPAREN )
            // Parser/Phonix.g:426:5: LPAREN ( param )* RPAREN
            {
            	Match(input,LPAREN,FOLLOW_LPAREN_in_paramList2677); 
            	// Parser/Phonix.g:427:5: ( param )*
            	do 
            	{
            	    int alt39 = 2;
            	    int LA39_0 = input.LA(1);

            	    if ( ((LA39_0 >= NUMBER && LA39_0 <= LABEL)) )
            	    {
            	        alt39 = 1;
            	    }


            	    switch (alt39) 
            		{
            			case 1 :
            			    // Parser/Phonix.g:427:6: param
            			    {
            			    	PushFollow(FOLLOW_param_in_paramList2685);
            			    	param80 = param();
            			    	state.followingStackPointer--;

            			    	 val.Add(((param80 != null) ? param80.str : default(string)), ((param80 != null) ? param80.val : default(object))); 

            			    }
            			    break;

            			default:
            			    goto loop39;
            	    }
            	} while (true);

            	loop39:
            		;	// Stops C# compiler whining that label 'loop39' has no statements

            	Match(input,RPAREN,FOLLOW_RPAREN_in_paramList2696); 

            }

        }

        catch (RecognitionException re) 
        {
            _parseError = true;
            Console.Error.WriteLine(String.Format(
                "{0} line {1}: Unexpected {2}",
                _currentFile, 
                re.Line,
                GetTokenErrorDisplay(re.Token))
            );
            Recover(input,re);
        }
        catch (ParseException parseEx)
        {
            // parse exceptions should propagate from their original source
            throw;
        }
        catch (PhonixException px)
        {
            IToken token = input.LT(-1);
            Console.Error.WriteLine(String.Format("{0} line {1}: {2}", _currentFile, token.Line, px.Message));
            _parseError = true;
        }
        catch (ArgumentNullException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        catch (NullReferenceException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        finally 
    	{
        }
        return val;
    }
    // $ANTLR end "paramList"

    public class param_return : ParserRuleReturnScope
    {
        public string str;
        public object val;
    };

    // $ANTLR start "param"
    // Parser/Phonix.g:431:1: param returns [string str, object val] : label ( EQ paramVal )? ;
    public PhonixParser.param_return param() // throws RecognitionException [1]
    {   
        PhonixParser.param_return retval = new PhonixParser.param_return();
        retval.Start = input.LT(1);

        string label81 = default(string);

        object paramVal82 = default(object);


        try 
    	{
            // Parser/Phonix.g:431:39: ( label ( EQ paramVal )? )
            // Parser/Phonix.g:432:5: label ( EQ paramVal )?
            {
            	PushFollow(FOLLOW_label_in_param2717);
            	label81 = label();
            	state.followingStackPointer--;

            	// Parser/Phonix.g:432:11: ( EQ paramVal )?
            	int alt40 = 2;
            	int LA40_0 = input.LA(1);

            	if ( (LA40_0 == EQ) )
            	{
            	    alt40 = 1;
            	}
            	switch (alt40) 
            	{
            	    case 1 :
            	        // Parser/Phonix.g:432:12: EQ paramVal
            	        {
            	        	Match(input,EQ,FOLLOW_EQ_in_param2720); 
            	        	PushFollow(FOLLOW_paramVal_in_param2722);
            	        	paramVal82 = paramVal();
            	        	state.followingStackPointer--;


            	        }
            	        break;

            	}

            	 retval.str =  label81; retval.val =  paramVal82; 

            }

            retval.Stop = input.LT(-1);

        }

        catch (RecognitionException re) 
        {
            _parseError = true;
            Console.Error.WriteLine(String.Format(
                "{0} line {1}: Unexpected {2}",
                _currentFile, 
                re.Line,
                GetTokenErrorDisplay(re.Token))
            );
            Recover(input,re);
        }
        catch (ParseException parseEx)
        {
            // parse exceptions should propagate from their original source
            throw;
        }
        catch (PhonixException px)
        {
            IToken token = input.LT(-1);
            Console.Error.WriteLine(String.Format("{0} line {1}: {2}", _currentFile, token.Line, px.Message));
            _parseError = true;
        }
        catch (ArgumentNullException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        catch (NullReferenceException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        finally 
    	{
        }
        return retval;
    }
    // $ANTLR end "param"


    // $ANTLR start "paramVal"
    // Parser/Phonix.g:436:1: paramVal returns [object val] : ( str | matrix );
    public object paramVal() // throws RecognitionException [1]
    {   
        object val = default(object);

        string str83 = default(string);

        FeatureMatrix matrix84 = default(FeatureMatrix);


        try 
    	{
            // Parser/Phonix.g:436:30: ( str | matrix )
            int alt41 = 2;
            int LA41_0 = input.LA(1);

            if ( ((LA41_0 >= NUMBER && LA41_0 <= QSTR)) )
            {
                alt41 = 1;
            }
            else if ( (LA41_0 == LBRACE) )
            {
                alt41 = 2;
            }
            else 
            {
                NoViableAltException nvae_d41s0 =
                    new NoViableAltException("", 41, 0, input);

                throw nvae_d41s0;
            }
            switch (alt41) 
            {
                case 1 :
                    // Parser/Phonix.g:437:9: str
                    {
                    	PushFollow(FOLLOW_str_in_paramVal2755);
                    	str83 = str();
                    	state.followingStackPointer--;

                    	 val =  str83; 

                    }
                    break;
                case 2 :
                    // Parser/Phonix.g:438:9: matrix
                    {
                    	PushFollow(FOLLOW_matrix_in_paramVal2767);
                    	matrix84 = matrix();
                    	state.followingStackPointer--;

                    	 val =  matrix84; 

                    }
                    break;

            }
        }

        catch (RecognitionException re) 
        {
            _parseError = true;
            Console.Error.WriteLine(String.Format(
                "{0} line {1}: Unexpected {2}",
                _currentFile, 
                re.Line,
                GetTokenErrorDisplay(re.Token))
            );
            Recover(input,re);
        }
        catch (ParseException parseEx)
        {
            // parse exceptions should propagate from their original source
            throw;
        }
        catch (PhonixException px)
        {
            IToken token = input.LT(-1);
            Console.Error.WriteLine(String.Format("{0} line {1}: {2}", _currentFile, token.Line, px.Message));
            _parseError = true;
        }
        catch (ArgumentNullException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        catch (NullReferenceException)
        {
            if (_parseError)
            {
                // after a parsing error, all bets are off, so we swallow this exception
            }
            else
            {
                throw;
            }
        }
        finally 
    	{
        }
        return val;
    }
    // $ANTLR end "paramVal"

    // Delegated rules


   	protected DFA33 dfa33;
   	protected DFA34 dfa34;
	private void InitializeCyclicDFAs()
	{
    	this.dfa33 = new DFA33(this);
    	this.dfa34 = new DFA34(this);


	}

    const string DFA33_eotS =
        "\x10\uffff";
    const string DFA33_eofS =
        "\x10\uffff";
    const string DFA33_minS =
        "\x05\x04\x05\uffff\x01\x06\x01\x04\x01\uffff\x01\x04\x02\uffff";
    const string DFA33_maxS =
        "\x05\x28\x05\uffff\x01\x28\x01\x25\x01\uffff\x01\x28\x02\uffff";
    const string DFA33_acceptS =
        "\x05\uffff\x01\x04\x01\x06\x01\x07\x01\x08\x01\x02\x02\uffff\x01"+
        "\x05\x01\uffff\x01\x01\x01\x03";
    const string DFA33_specialS =
        "\x10\uffff}>";
    static readonly string[] DFA33_transitionS = {
            "\x02\x05\x01\x06\x05\uffff\x01\x08\x0d\uffff\x01\x07\x0a\uffff"+
            "\x01\x04\x01\x03\x01\x01\x01\x02",
            "\x03\x0c\x01\x0b\x03\x0c\x01\uffff\x01\x0a\x01\x09\x0c\uffff"+
            "\x01\x0c\x0a\uffff\x04\x0c",
            "\x03\x0c\x01\x0b\x03\x0c\x01\uffff\x01\x0a\x01\x09\x0c\uffff"+
            "\x01\x0c\x0a\uffff\x04\x0c",
            "\x03\x0c\x01\x0b\x03\x0c\x01\uffff\x01\x0a\x01\x09\x0c\uffff"+
            "\x01\x0c\x0a\uffff\x04\x0c",
            "\x03\x0c\x01\x0b\x03\x0c\x01\uffff\x01\x0a\x01\x09\x0c\uffff"+
            "\x01\x0c\x0a\uffff\x04\x0c",
            "",
            "",
            "",
            "",
            "",
            "\x01\x0c\x01\x09\x05\uffff\x01\x09\x04\uffff\x04\x0c\x0f\uffff"+
            "\x01\x0d\x03\x0c",
            "\x02\x0f\x1f\uffff\x01\x0e",
            "",
            "\x03\x09\x01\uffff\x03\x09\x01\uffff\x01\x09\x01\x0c\x0c\uffff"+
            "\x01\x09\x0a\uffff\x04\x09",
            "",
            ""
    };

    static readonly short[] DFA33_eot = DFA.UnpackEncodedString(DFA33_eotS);
    static readonly short[] DFA33_eof = DFA.UnpackEncodedString(DFA33_eofS);
    static readonly char[] DFA33_min = DFA.UnpackEncodedStringToUnsignedChars(DFA33_minS);
    static readonly char[] DFA33_max = DFA.UnpackEncodedStringToUnsignedChars(DFA33_maxS);
    static readonly short[] DFA33_accept = DFA.UnpackEncodedString(DFA33_acceptS);
    static readonly short[] DFA33_special = DFA.UnpackEncodedString(DFA33_specialS);
    static readonly short[][] DFA33_transition = DFA.UnpackEncodedStringArray(DFA33_transitionS);

    protected class DFA33 : DFA
    {
        public DFA33(BaseRecognizer recognizer)
        {
            this.recognizer = recognizer;
            this.decisionNumber = 33;
            this.eot = DFA33_eot;
            this.eof = DFA33_eof;
            this.min = DFA33_min;
            this.max = DFA33_max;
            this.accept = DFA33_accept;
            this.special = DFA33_special;
            this.transition = DFA33_transition;

        }

        override public string Description
        {
            get { return "354:1: matrixVal returns [object val] : ( scalarVal | scalarCmp | scalarOp | binaryVal | bareVal | nullVal | variableVal | tierVal );"; }
        }

    }

    const string DFA34_eotS =
        "\x0c\uffff";
    const string DFA34_eofS =
        "\x0c\uffff";
    const string DFA34_minS =
        "\x01\x25\x04\x0c\x02\x07\x05\uffff";
    const string DFA34_maxS =
        "\x01\x28\x04\x0d\x02\x25\x05\uffff";
    const string DFA34_acceptS =
        "\x07\uffff\x01\x02\x01\x01\x01\x03\x01\x05\x01\x04";
    const string DFA34_specialS =
        "\x0c\uffff}>";
    static readonly string[] DFA34_transitionS = {
            "\x01\x04\x01\x03\x01\x01\x01\x02",
            "\x01\x05\x01\x06",
            "\x01\x05\x01\x06",
            "\x01\x05\x01\x06",
            "\x01\x05\x01\x06",
            "\x01\x09\x05\uffff\x01\x08\x17\uffff\x01\x07",
            "\x01\x0a\x1d\uffff\x01\x0b",
            "",
            "",
            "",
            "",
            ""
    };

    static readonly short[] DFA34_eot = DFA.UnpackEncodedString(DFA34_eotS);
    static readonly short[] DFA34_eof = DFA.UnpackEncodedString(DFA34_eofS);
    static readonly char[] DFA34_min = DFA.UnpackEncodedStringToUnsignedChars(DFA34_minS);
    static readonly char[] DFA34_max = DFA.UnpackEncodedStringToUnsignedChars(DFA34_maxS);
    static readonly short[] DFA34_accept = DFA.UnpackEncodedString(DFA34_acceptS);
    static readonly short[] DFA34_special = DFA.UnpackEncodedString(DFA34_specialS);
    static readonly short[][] DFA34_transition = DFA.UnpackEncodedStringArray(DFA34_transitionS);

    protected class DFA34 : DFA
    {
        public DFA34(BaseRecognizer recognizer)
        {
            this.recognizer = recognizer;
            this.decisionNumber = 34;
            this.eot = DFA34_eot;
            this.eof = DFA34_eof;
            this.min = DFA34_min;
            this.max = DFA34_max;
            this.accept = DFA34_accept;
            this.special = DFA34_special;
            this.transition = DFA34_transition;

        }

        override public string Description
        {
            get { return "369:1: scalarCmp returns [IMatchable val] : ( scalarFeature LANGLE RANGLE NUMBER | scalarFeature LANGLE NUMBER | scalarFeature LANGLE EQ NUMBER | scalarFeature RANGLE NUMBER | scalarFeature RANGLE EQ NUMBER );"; }
        }

    }

 

    public static readonly BitSet FOLLOW_STR_in_str658 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_QSTR_in_str670 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_LABEL_in_str682 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_NUMBER_in_str694 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_LABEL_in_label720 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_NUMBER_in_label732 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_phonixDecl_in_parseRoot753 = new BitSet(new ulong[]{0x000000000007C000UL});
    public static readonly BitSet FOLLOW_EOF_in_parseRoot756 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_importDecl_in_phonixDecl776 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_featureDecl_in_phonixDecl786 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_featureValueGroupDecl_in_phonixDecl798 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_symbolDecl_in_phonixDecl808 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_ruleDecl_in_phonixDecl820 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_syllableDecl_in_phonixDecl832 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_IMPORT_in_importDecl851 = new BitSet(new ulong[]{0x000001E000000000UL});
    public static readonly BitSet FOLLOW_str_in_importDecl853 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_FEATURE_in_featureDecl883 = new BitSet(new ulong[]{0x000001E000000000UL});
    public static readonly BitSet FOLLOW_str_in_featureDecl885 = new BitSet(new ulong[]{0x0000000000000402UL});
    public static readonly BitSet FOLLOW_paramList_in_featureDecl887 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_str_in_feature914 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_str_in_unaryFeature940 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_str_in_binaryFeature966 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_str_in_scalarFeature992 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_str_in_nodeFeature1018 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_FEATURE_in_featureValueGroupDecl1043 = new BitSet(new ulong[]{0x0000000000000100UL});
    public static readonly BitSet FOLLOW_LBRACE_in_featureValueGroupDecl1045 = new BitSet(new ulong[]{0x000001E000000000UL});
    public static readonly BitSet FOLLOW_str_in_featureValueGroupDecl1047 = new BitSet(new ulong[]{0x0000000000000200UL});
    public static readonly BitSet FOLLOW_RBRACE_in_featureValueGroupDecl1049 = new BitSet(new ulong[]{0x0000000000000100UL});
    public static readonly BitSet FOLLOW_matrix_in_featureValueGroupDecl1051 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_LBRACE_in_featureValueGroup1077 = new BitSet(new ulong[]{0x000001E000000000UL});
    public static readonly BitSet FOLLOW_str_in_featureValueGroup1079 = new BitSet(new ulong[]{0x0000000000000200UL});
    public static readonly BitSet FOLLOW_RBRACE_in_featureValueGroup1081 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_SYMBOL_in_symbolDecl1107 = new BitSet(new ulong[]{0x000001E000000000UL});
    public static readonly BitSet FOLLOW_str_in_symbolDecl1109 = new BitSet(new ulong[]{0x0000000000000500UL});
    public static readonly BitSet FOLLOW_paramList_in_symbolDecl1111 = new BitSet(new ulong[]{0x0000000000000100UL});
    public static readonly BitSet FOLLOW_matrix_in_symbolDecl1114 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_str_in_symbolStr1145 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_RULE_in_ruleDecl1171 = new BitSet(new ulong[]{0x000001E000000000UL});
    public static readonly BitSet FOLLOW_str_in_ruleDecl1173 = new BitSet(new ulong[]{0x000001E000000540UL});
    public static readonly BitSet FOLLOW_paramList_in_ruleDecl1175 = new BitSet(new ulong[]{0x000001E000000540UL});
    public static readonly BitSet FOLLOW_rule_in_ruleDecl1178 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_ruleAction_in_rule1204 = new BitSet(new ulong[]{0x0000000000400002UL});
    public static readonly BitSet FOLLOW_SLASH_in_rule1222 = new BitSet(new ulong[]{0x000001E006400502UL});
    public static readonly BitSet FOLLOW_ruleContext_in_rule1228 = new BitSet(new ulong[]{0x0000000000400002UL});
    public static readonly BitSet FOLLOW_SLASH_in_rule1232 = new BitSet(new ulong[]{0x0000000000400002UL});
    public static readonly BitSet FOLLOW_SLASH_in_rule1248 = new BitSet(new ulong[]{0x000001E006000500UL});
    public static readonly BitSet FOLLOW_ruleContext_in_rule1252 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_nullableMatchTerm_in_ruleAction1291 = new BitSet(new ulong[]{0x000001E001000540UL});
    public static readonly BitSet FOLLOW_ARROW_in_ruleAction1301 = new BitSet(new ulong[]{0x000001E000000140UL});
    public static readonly BitSet FOLLOW_actionTerm_in_ruleAction1309 = new BitSet(new ulong[]{0x000001E000000142UL});
    public static readonly BitSet FOLLOW_matchableMatrix_in_matchTerm1343 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_symbolStr_in_matchTerm1355 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_matchTerm_in_nullableMatchTerm1381 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_NULL_in_nullableMatchTerm1393 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_LPAREN_in_optionalMatchTerm1420 = new BitSet(new ulong[]{0x000001E000000100UL});
    public static readonly BitSet FOLLOW_matchTerm_in_optionalMatchTerm1424 = new BitSet(new ulong[]{0x000001E000000900UL});
    public static readonly BitSet FOLLOW_RPAREN_in_optionalMatchTerm1430 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_combinableMatrix_in_actionTerm1451 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_symbolStr_in_actionTerm1463 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_NULL_in_actionTerm1475 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_BOUNDARY_in_ruleContext1503 = new BitSet(new ulong[]{0x000001E002000500UL});
    public static readonly BitSet FOLLOW_contextTerm_in_ruleContext1517 = new BitSet(new ulong[]{0x000001E002000500UL});
    public static readonly BitSet FOLLOW_UNDERSCORE_in_ruleContext1528 = new BitSet(new ulong[]{0x000001E004000502UL});
    public static readonly BitSet FOLLOW_contextTerm_in_ruleContext1537 = new BitSet(new ulong[]{0x000001E004000502UL});
    public static readonly BitSet FOLLOW_BOUNDARY_in_ruleContext1549 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_matchableMatrix_in_contextTerm1582 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_symbolStr_in_contextTerm1594 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_multiTerm_in_contextTerm1606 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_optionalMatchTerm_in_multiTerm1628 = new BitSet(new ulong[]{0x0000000000000052UL});
    public static readonly BitSet FOLLOW_NULL_in_multiTerm1651 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_PLUS_in_multiTerm1663 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_SYLLABLE_in_syllableDecl1695 = new BitSet(new ulong[]{0x0000000000180400UL});
    public static readonly BitSet FOLLOW_paramList_in_syllableDecl1697 = new BitSet(new ulong[]{0x0000000000180000UL});
    public static readonly BitSet FOLLOW_ONSET_in_syllableDecl1705 = new BitSet(new ulong[]{0x000001E000000500UL});
    public static readonly BitSet FOLLOW_syllableTermList_in_syllableDecl1709 = new BitSet(new ulong[]{0x0000000000180000UL});
    public static readonly BitSet FOLLOW_NUCLEUS_in_syllableDecl1720 = new BitSet(new ulong[]{0x000001E000000500UL});
    public static readonly BitSet FOLLOW_syllableTermList_in_syllableDecl1724 = new BitSet(new ulong[]{0x0000000000300002UL});
    public static readonly BitSet FOLLOW_CODA_in_syllableDecl1735 = new BitSet(new ulong[]{0x000001E000000500UL});
    public static readonly BitSet FOLLOW_syllableTermList_in_syllableDecl1739 = new BitSet(new ulong[]{0x0000000000200002UL});
    public static readonly BitSet FOLLOW_matchTerm_in_syllableTermList1778 = new BitSet(new ulong[]{0x000001E000000502UL});
    public static readonly BitSet FOLLOW_optionalMatchTerm_in_syllableTermList1790 = new BitSet(new ulong[]{0x000001E000000502UL});
    public static readonly BitSet FOLLOW_LBRACE_in_matrix1827 = new BitSet(new ulong[]{0x000001E004001770UL});
    public static readonly BitSet FOLLOW_matrixElement_in_matrix1836 = new BitSet(new ulong[]{0x000001E004001770UL});
    public static readonly BitSet FOLLOW_RBRACE_in_matrix1848 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_LBRACE_in_matchableMatrix1879 = new BitSet(new ulong[]{0x000001E004001770UL});
    public static readonly BitSet FOLLOW_matrixElement_in_matchableMatrix1888 = new BitSet(new ulong[]{0x000001E004001770UL});
    public static readonly BitSet FOLLOW_RBRACE_in_matchableMatrix1900 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_LBRACE_in_combinableMatrix1931 = new BitSet(new ulong[]{0x000001E004001770UL});
    public static readonly BitSet FOLLOW_matrixElement_in_combinableMatrix1940 = new BitSet(new ulong[]{0x000001E004001770UL});
    public static readonly BitSet FOLLOW_RBRACE_in_combinableMatrix1952 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_matrixVal_in_matrixElement1985 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_featureValueGroup_in_matrixElement2007 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_symbolMatrix_in_matrixElement2021 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_LPAREN_in_symbolMatrix2050 = new BitSet(new ulong[]{0x000001E000000100UL});
    public static readonly BitSet FOLLOW_symbolStr_in_symbolMatrix2052 = new BitSet(new ulong[]{0x0000000000000800UL});
    public static readonly BitSet FOLLOW_RPAREN_in_symbolMatrix2054 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_scalarVal_in_matrixVal2084 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_scalarCmp_in_matrixVal2098 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_scalarOp_in_matrixVal2112 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_binaryVal_in_matrixVal2127 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_bareVal_in_matrixVal2141 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_nullVal_in_matrixVal2157 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_variableVal_in_matrixVal2173 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_tierVal_in_matrixVal2185 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_scalarFeature_in_scalarVal2212 = new BitSet(new ulong[]{0x0000000000000080UL});
    public static readonly BitSet FOLLOW_EQ_in_scalarVal2214 = new BitSet(new ulong[]{0x0000002000000000UL});
    public static readonly BitSet FOLLOW_NUMBER_in_scalarVal2216 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_scalarFeature_in_scalarCmp2242 = new BitSet(new ulong[]{0x0000000000001000UL});
    public static readonly BitSet FOLLOW_LANGLE_in_scalarCmp2244 = new BitSet(new ulong[]{0x0000000000002000UL});
    public static readonly BitSet FOLLOW_RANGLE_in_scalarCmp2246 = new BitSet(new ulong[]{0x0000002000000000UL});
    public static readonly BitSet FOLLOW_NUMBER_in_scalarCmp2248 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_scalarFeature_in_scalarCmp2260 = new BitSet(new ulong[]{0x0000000000001000UL});
    public static readonly BitSet FOLLOW_LANGLE_in_scalarCmp2262 = new BitSet(new ulong[]{0x0000002000000000UL});
    public static readonly BitSet FOLLOW_NUMBER_in_scalarCmp2264 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_scalarFeature_in_scalarCmp2276 = new BitSet(new ulong[]{0x0000000000001000UL});
    public static readonly BitSet FOLLOW_LANGLE_in_scalarCmp2278 = new BitSet(new ulong[]{0x0000000000000080UL});
    public static readonly BitSet FOLLOW_EQ_in_scalarCmp2280 = new BitSet(new ulong[]{0x0000002000000000UL});
    public static readonly BitSet FOLLOW_NUMBER_in_scalarCmp2282 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_scalarFeature_in_scalarCmp2294 = new BitSet(new ulong[]{0x0000000000002000UL});
    public static readonly BitSet FOLLOW_RANGLE_in_scalarCmp2296 = new BitSet(new ulong[]{0x0000002000000000UL});
    public static readonly BitSet FOLLOW_NUMBER_in_scalarCmp2298 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_scalarFeature_in_scalarCmp2310 = new BitSet(new ulong[]{0x0000000000002000UL});
    public static readonly BitSet FOLLOW_RANGLE_in_scalarCmp2312 = new BitSet(new ulong[]{0x0000000000000080UL});
    public static readonly BitSet FOLLOW_EQ_in_scalarCmp2314 = new BitSet(new ulong[]{0x0000002000000000UL});
    public static readonly BitSet FOLLOW_NUMBER_in_scalarCmp2316 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_scalarFeature_in_scalarOp2342 = new BitSet(new ulong[]{0x0000000000000080UL});
    public static readonly BitSet FOLLOW_EQ_in_scalarOp2344 = new BitSet(new ulong[]{0x0000000000000010UL});
    public static readonly BitSet FOLLOW_PLUS_in_scalarOp2346 = new BitSet(new ulong[]{0x0000002000000000UL});
    public static readonly BitSet FOLLOW_NUMBER_in_scalarOp2348 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_scalarFeature_in_scalarOp2360 = new BitSet(new ulong[]{0x0000000000000080UL});
    public static readonly BitSet FOLLOW_EQ_in_scalarOp2362 = new BitSet(new ulong[]{0x0000000000000020UL});
    public static readonly BitSet FOLLOW_MINUS_in_scalarOp2364 = new BitSet(new ulong[]{0x0000002000000000UL});
    public static readonly BitSet FOLLOW_NUMBER_in_scalarOp2366 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_PLUS_in_binaryVal2394 = new BitSet(new ulong[]{0x000001E000000000UL});
    public static readonly BitSet FOLLOW_binaryFeature_in_binaryVal2396 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_MINUS_in_binaryVal2410 = new BitSet(new ulong[]{0x000001E000000000UL});
    public static readonly BitSet FOLLOW_binaryFeature_in_binaryVal2412 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_unaryFeature_in_unaryVal2436 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_NULL_in_nullVal2457 = new BitSet(new ulong[]{0x000001E000000000UL});
    public static readonly BitSet FOLLOW_feature_in_nullVal2459 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_BOUNDARY_in_variableVal2477 = new BitSet(new ulong[]{0x000001E000000000UL});
    public static readonly BitSet FOLLOW_feature_in_variableVal2479 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_feature_in_bareVal2498 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_LANGLE_in_tierVal2530 = new BitSet(new ulong[]{0x000001E0003C0040UL});
    public static readonly BitSet FOLLOW_NULL_in_tierVal2538 = new BitSet(new ulong[]{0x000001E0003C0000UL});
    public static readonly BitSet FOLLOW_SYLLABLE_in_tierVal2558 = new BitSet(new ulong[]{0x0000000000002000UL});
    public static readonly BitSet FOLLOW_ONSET_in_tierVal2573 = new BitSet(new ulong[]{0x0000000000002000UL});
    public static readonly BitSet FOLLOW_NUCLEUS_in_tierVal2591 = new BitSet(new ulong[]{0x0000000000002000UL});
    public static readonly BitSet FOLLOW_CODA_in_tierVal2607 = new BitSet(new ulong[]{0x0000000000002000UL});
    public static readonly BitSet FOLLOW_str_in_tierVal2626 = new BitSet(new ulong[]{0x0000000000002000UL});
    public static readonly BitSet FOLLOW_RANGLE_in_tierVal2648 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_LPAREN_in_paramList2677 = new BitSet(new ulong[]{0x0000006000000800UL});
    public static readonly BitSet FOLLOW_param_in_paramList2685 = new BitSet(new ulong[]{0x0000006000000800UL});
    public static readonly BitSet FOLLOW_RPAREN_in_paramList2696 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_label_in_param2717 = new BitSet(new ulong[]{0x0000000000000082UL});
    public static readonly BitSet FOLLOW_EQ_in_param2720 = new BitSet(new ulong[]{0x000001E000000100UL});
    public static readonly BitSet FOLLOW_paramVal_in_param2722 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_str_in_paramVal2755 = new BitSet(new ulong[]{0x0000000000000002UL});
    public static readonly BitSet FOLLOW_matrix_in_paramVal2767 = new BitSet(new ulong[]{0x0000000000000002UL});

}
}