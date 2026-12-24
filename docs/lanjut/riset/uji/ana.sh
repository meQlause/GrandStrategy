#!/bin/bash
# ana.sh <src root> <out dir>: build src with the SDK's own analyzers only
O=$2; mkdir -p $O; rsync -a --delete --exclude bin --exclude obj $1/{src,tests} $O/; cp $1/.editorconfig $1/*.xml $O/ 2>/dev/null
NJ=/usr/lib/dotnet/sdk/8.0.134/Newtonsoft.Json.dll
sed -e '/PackageReference/d' -e 's/<TreatWarningsAsErrors>true/<TreatWarningsAsErrors>false/' -e "s#<ItemGroup>#<ItemGroup><Reference Include=\"Newtonsoft.Json\"><HintPath>$NJ</HintPath></Reference>#" $1/Directory.Build.props > $O/Directory.Build.props
find $O/src -name '*.csproj' -exec sed -i '/<PackageReference/d' {} +
cd $O; for p in Sim Console; do [ -d src/$p ] && dotnet build src/$p/$p.csproj -c Release --nologo -v q 2>&1; done | grep -oE 'src/[^ ]+\.cs\([0-9,]+\): (error|warning) .*' | sed 's/ \[.*//; s/ (https.*//' | sort -u > $O/warn.txt; wc -l < $O/warn.txt
