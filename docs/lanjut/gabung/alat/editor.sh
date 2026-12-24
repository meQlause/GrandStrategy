#!/bin/bash
# editor.sh <build dir> <assets> <projdir>: compile with Editor scripts and UNITY_EDITOR defined
~/work/shim/unity.sh $1 $2 $3 >/dev/null; sed -i 's# Exclude="[^"]*"##; s#UNITY_ANDROID;#UNITY_ANDROID;UNITY_EDITOR;#; s#<Compile Include="[^"]*stubs/\*.cs" />#&<Compile Include="'$HOME'/work/unity/ed/*.cs" />#' $3/uc.csproj; cd $3; dotnet build uc.csproj --nologo -v q 2>&1 | grep -oE '[^/ ]+\.cs\([0-9,]+\): error .*' | sed 's/ \[.*//' | sort -u
