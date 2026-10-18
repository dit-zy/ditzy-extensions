#!/usr/bin/env bash

PNAME="DitzyExtensions"

[[ "$1" != "-t" ]] || PNAME="DitzyExtensions.Testing"
[[ "$1" != "-g" ]] || PNAME="DitzyExtensions.Generators"

DIR="$( cd "$( dirname "${BASH_SOURCE[0]}" )" && pwd )"
build_dir="$DIR/../$PNAME/bin/Release"

csproj="$DIR/../$PNAME/$PNAME.csproj"

version=$(grep '<Version>[^<]\+</Version>' "$csproj" | grep -o '>[^<]\+<' | grep -o '[^<>]\+')

dotnet nuget push --source local-package-cache "$build_dir/$PNAME.$version.nupkg"