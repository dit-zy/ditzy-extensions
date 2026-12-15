#!/usr/bin/env bash

PNAME="DitzyExtensions"
NUGET_SOURCE="--source local-package-cache"
DRY=0

[[ "$1" != "-t" ]] || PNAME="DitzyExtensions.Testing"
[[ "$1" != "-g" ]] || PNAME="DitzyExtensions.Generators"
[[ "$1" != "--public" && "$2" != "--public" ]] || NUGET_SOURCE=""
[[ "$1" != "--dry" && "$2" != "--dry" && "$3" != "--dry" ]] || DRY=1

DIR="$( cd "$( dirname "${BASH_SOURCE[0]}" )" && pwd )"
build_dir="$DIR/../$PNAME/bin/Release"

csproj="$DIR/../$PNAME/$PNAME.csproj"
version=$(grep '<Version>[^<]\+</Version>' "$csproj" | grep -o '>[^<]\+<' | grep -o '[^<>]\+')
package_file="$build_dir/$PNAME.$version.nupkg"

echo "publishing $package_file to $([[ -n "$NUGET_SOURCE" ]] && echo "local" || echo "public") nuget"
if [[ "$DRY" -eq 1 ]]; then
  echo "dry run. exiting without real publish."
  exit 
fi

cmd='dotnet nuget push '"$NUGET_SOURCE"' "'"$package_file"'"'
echo "running: $cmd"
eval "$cmd"