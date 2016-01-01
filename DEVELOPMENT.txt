This file contains build instructions and requirements for building Phonix.

The Phonix build assumes that you have the usual suite of Linux and GNU dev utils, which are
standard on almost any distribution of Linux or POSIX these days. Aside from those, you need
the following:

* A Java Runtime v. 1.5 or greater
* The Mono .NET runtime and build tools, including gmcs
* The NUnit framework for running unit tests

If you're running some variant of debian, then you should install all of the following:

debhelper (>= 7.0.50~)
mono-devel (>= 2.10.0)
default-jre
nunit-console (>= 2.6)
texinfo

Once you have all of the requirements, building should be very simple:

make 
make test 
sudo make install

There are a variety of other targets in the Makefile, but you probably won't need them
except under unusual circumstances. Note that the "install" target is kind of shaky right
now, and might fail if you have an unusual system configuration. Also note that the relative
paths in the Makefile all assume that you are building from the root. Running "make" in any
subdirectory is not supported. Since the directory structure is currently very flat, this is
rarely a problem.
