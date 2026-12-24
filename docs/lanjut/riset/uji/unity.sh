#!/bin/bash
# unity.sh <build dir> <unity scripts src dir> <proj dir>
O=$1; U=$2; D=$3; mkdir -p $D; cat > $D/uc.csproj <<X
<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><TargetFramework>netstandard2.1</TargetFramework><LangVersion>9.0</LangVersion><Nullable>disable</Nullable><AllowUnsafeBlocks>true</AllowUnsafeBlocks><EnableDefaultCompileItems>false</EnableDefaultCompileItems><TreatWarningsAsErrors>false</TreatWarningsAsErrors><NoWarn>CS0649;CS0169;CS0414;CS8632;MSB3277;MSB3243;CS0618;CS1701</NoWarn><DefineConstants>UNITY_ANDROID;UNITY_6000_0_OR_NEWER</DefineConstants></PropertyGroup>
<ItemGroup><Compile Include="$U/**/*.cs" Exclude="$U/**/Editor/**" /><Compile Include="$HOME/work/unity/stubs/*.cs" />
<Reference Include="$HOME/work/unity/um/lib/netstandard2.0/UnityEngine*.dll" /><Reference Include="$O/src/Sim/bin/Release/netstandard2.1/GS.*.dll" /><Reference Include="$O/src/Land/bin/Release/netstandard2.1/GS.Land.dll" Condition="Exists('$O/src/Land')" /><Reference Include="/usr/lib/dotnet/sdk/8.0.134/Newtonsoft.Json.dll" /></ItemGroup></Project>
X
cd $D; dotnet build uc.csproj --nologo -v q 2>&1 | grep -oE '[^/ ]+\.cs\([0-9,]+\): error .*' | sed 's/ \[.*//' | sort -u
