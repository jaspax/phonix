# Convenience wrappers. The build itself is driven by dotnet and Phonix.slnx;
# `dotnet build` / `dotnet test` work directly without this file.

DOTNET ?= dotnet
CONFIG ?= Debug

DOC_DIR=doc
DOC_SRC=$(DOC_DIR)/phonix.texinfo
DOC_PDF=$(DOC_DIR)/PhonixManual.pdf
DOC_HTML=$(DOC_DIR)/PhonixManual.html
DOC_INFO=$(DOC_DIR)/phonix.info
DOC_FILES=$(DOC_PDF) $(DOC_HTML) $(DOC_INFO)

.PHONY: build test unittest teste2e parser doc clean

build:
	$(DOTNET) build -c $(CONFIG)

# unit and end-to-end tests
test:
	$(DOTNET) test -c $(CONFIG)

unittest:
	$(DOTNET) test Test/Phonix.Test.csproj -c $(CONFIG)

teste2e:
	$(DOTNET) test TestE2E/Phonix.TestE2E.csproj -c $(CONFIG)

# Regenerate the committed ANTLR3 parser after editing Parser/Phonix.g (needs Java).
parser:
	Parser/generate.sh

doc: $(DOC_FILES)

$(DOC_PDF): $(DOC_SRC)
	texi2pdf -b -c -o $@ $<

$(DOC_HTML): $(DOC_SRC)
	makeinfo --html --no-headers --no-split -o $@ $<

$(DOC_INFO): $(DOC_SRC)
	makeinfo -o $@ $<

clean:
	$(DOTNET) clean -c $(CONFIG)
	rm -f $(DOC_FILES)
