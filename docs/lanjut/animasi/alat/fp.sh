#!/bin/bash
O=$1; mkdir -p $O/fp; cp ~/work/fp/Program.cs $O/fp/; cat > $O/fp/fp.csproj <<X
<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net8.0</TargetFramework><Nullable>disable</Nullable><LangVersion>latest</LangVersion><AssemblyName>fp</AssemblyName><TreatWarningsAsErrors>false</TreatWarningsAsErrors></PropertyGroup><ItemGroup><ProjectReference Include="$O/src/Sim/Sim.csproj" /></ItemGroup></Project>
X
cd $O; dotnet build fp/fp.csproj -c Release --nologo -v q 2>&1 | grep -E 'error|Error' | sort -u | head
