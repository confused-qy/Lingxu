#!/bin/bash
set -euo pipefail

script_dir="$(cd "$(dirname "$0")" && pwd)"
cd "$script_dir"

dotnet --roll-forward Major ../Tools/Luban/Luban.dll \
    -t server \
    -c cs-bin \
    -d bin \
    --conf luban.conf \
    -x outputCodeDir=../../Violet_Servers/02_Library/LubanManager/Code/Generated \
    -x outputDataDir=../../Violet_Servers/02_Library/LubanManager/Tb

# 同步 Unity 使用的运行库，并按客户端分组生成代码和数据。
unity_dir=../../MMO_RPG/Assets/Violet_Game
mkdir -p "$unity_dir/Plugins/Luban/Runtime"
cp ../../Violet_Servers/02_Library/LubanManager/LubanLib/*.cs "$unity_dir/Plugins/Luban/Runtime/"

dotnet --roll-forward Major ../Tools/Luban/Luban.dll \
    -t client \
    -c cs-bin \
    -d bin \
    --conf luban.conf \
    -x outputCodeDir="$unity_dir/Plugins/Luban/Generated" \
    -x outputDataDir="$unity_dir/Resources/Luban"
