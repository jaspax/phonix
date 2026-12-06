# Convenience wrappers. The build itself is driven by dotnet and Phonix.slnx;
# `dotnet build` / `dotnet test` work directly without this file.

DOTNET ?= dotnet
CONFIG ?= Debug

MDBOOK ?= mdbook

# Native (AOT-compiled) release binary for RID (default: this machine). AOT can't
# cross-compile between operating systems, so RID must match this machine's OS.
# Supported: linux-x64, win-x64, osx-arm64. Output goes to dist/<rid>/.
UNAME_S := $(shell uname -s)
ifeq ($(UNAME_S),Darwin)
RID ?= osx-arm64
else
RID ?= linux-x64
endif

.PHONY: build test unittest teste2e stdlib publish testpublish doc docserve clean

build:
	$(DOTNET) build -c $(CONFIG)

# unit and end-to-end tests
test:
	$(DOTNET) test -c $(CONFIG)

unittest:
	$(DOTNET) test Test/Phonix.Test.csproj -c $(CONFIG)

teste2e:
	$(DOTNET) test TestE2E/Phonix.TestE2E.csproj -c $(CONFIG)

# regenerate Parser/PrecompiledLibrary.Generated.cs after changing a std file in Resx/
stdlib:
	PHONIX_UPDATE_PRECOMPILED=1 $(DOTNET) test Test/Phonix.Test.csproj -c $(CONFIG) --filter "FullyQualifiedName~PrecompiledLibraryTest.UpdateGeneratedFile"

publish:
	$(DOTNET) publish Core -c Release -r $(RID) -o dist/$(RID)

# run the E2E suite against the published binary
testpublish: publish
	PHONIX_EXE=$(CURDIR)/dist/$(RID)/phonix $(DOTNET) test TestE2E/Phonix.TestE2E.csproj -c $(CONFIG)

# the manual (doc/src/*.md) as a website in doc/book/
doc:
	$(MDBOOK) build doc

# serve the manual locally, rebuilding on every change
docserve:
	$(MDBOOK) serve doc --open

clean:
	$(DOTNET) clean -c $(CONFIG)
	rm -rf doc/book dist
