# About Phonix

**Phonix** is a domain-specific language for modeling phonological transformations, both
synchronic linguistic processes and diachronic sound changes. It uses a simple notation to
represent phonological rules that is very similar to the standard notation used in
linguistic texts. **[Read the manual on the wiki](https://github.com/jaspax/phonix/wiki)**
for the full language reference.

Here's a sample from the Romanian example included in Phonix:

    import std.features 
    import std.symbols

    # 
    # Romanian palatalization rules
    #

    # Palatalize velars before front vowels
    rule palatalize-velars
    [+cons +hi] => [-ant +dist +dr *hi] / _ [+fr]

    # Palatalize dental fricatives before high front vowels
    rule palatalize-dentals
    [+cons +ant +cont -son] => [-ant +dist] / _ [+hi +fr]

Phonix supports all of the following features and more:

* Rules based on distinctive features, not string matching
* Built-in distinctive feature set based on standard linguistic literature
* Built-in symbol sets for both X-SAMPA and Unicode IPA
* Easy extensions for adding your own features or symbols
* Multi-character symbols (digraphs)
* Diacritic symbols (accent marks and Unicode combining characters)
* Persistent rules for maintaining syllable structures or stress rules
* A debugging mode that shows you exactly what your sound changes are doing

The Phonix interpreter is a command-line program designed for easy interoperability with
other common scripting tools. You invoke it on the command line like this:

    phonix language.phonix -i input_wordlist.txt -o output_wordlist.txt

Phonix is a single self-contained executable for Linux, Windows and macOS: there is no
runtime or anything else to install. Run `phonix -h` for a summary of the command-line
options.

The full manual, including the Phonix language reference, is on the
[project wiki](https://github.com/jaspax/phonix/wiki).

# Installation

Download the file for your platform from the
[Releases page](https://github.com/jaspax/phonix/releases) and put it somewhere on your
`PATH`:

| Platform | File |
|---|---|
| Linux (x64) | `phonix-linux-x64` |
| Windows (x64) | `phonix-win-x64.exe` |
| macOS (Apple Silicon) | `phonix-osx-arm64` |

On Linux and macOS, rename the file to `phonix` and make it executable:

    mv phonix-linux-x64 phonix    # or phonix-osx-arm64
    chmod +x phonix

**macOS:** the binary isn't signed by Apple, so the first time you run it macOS will
say it "cannot be opened because the developer cannot be verified". Clear the download
quarantine flag once and it will run normally:

    xattr -d com.apple.quarantine phonix

(Alternatively: try to run it once, then go to System Settings → Privacy & Security and
click **Open Anyway**.)

**Windows:** SmartScreen may warn that the app is unrecognized. Click **More info** →
**Run anyway**.

Other platforms (e.g. Linux on ARM, Intel Macs) don't have prebuilt binaries yet; please
open an issue if you need one, or build from source (see [CONTRIBUTING.md](CONTRIBUTING.md)).
