#!/bin/bash
# ucomp.sh: compile Unity scripts with stand-ins against sim dlls in ~/work/real
D=~/work/unity/proj; mkdir -p $D; U=/home/user/grandstrategy/unity/Assets/Scripts; O=~/work/real
cat > $D/uc.csproj <<X
<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><TargetFramework>netstandard2.1</TargetFramework><LangVersion>9.0</LangVersion><Nullable>disable</Nullable><AllowUnsafeBlocks>true</AllowUnsafeBlocks><EnableDefaultCompileItems>false</EnableDefaultCompileItems><NoWarn>CS0649;CS0169;CS0414;CS8632;MSB3277;MSB3243;CS0618;CS1701</NoWarn><DefineConstants>UNITY_ANDROID;UNITY_6000_0_OR_NEWER</DefineConstants></PropertyGroup>
<ItemGroup><Compile Include="$U/**/*.cs" Exclude="$U/**/Editor/**" /><Compile Include="$HOME/work/unity/stubs/*.cs" />
<Reference Include="$HOME/work/unity/um/lib/netstandard2.0/UnityEngine*.dll" /><Reference Include="$O/src/Sim/bin/Release/netstandard2.1/GS.*.dll" /><Reference Include="$O/src/Land/bin/Release/netstandard2.1/GS.Land.dll" /><Reference Include="$O/src/Shapes/bin/Release/netstandard2.1/GS.Shapes.dll" /><Reference Include="/usr/lib/dotnet/sdk/8.0.134/Newtonsoft.Json.dll" /></ItemGroup></Project>
X
cd $D; dotnet build uc.csproj --nologo -v q 2>&1 | grep -oE '[^/ ]+\.cs\([0-9,]+\): error .*|error .*' | sed 's/ \[.*//' | sort -u
