#!/bin/bash
set -eo pipefail

server_root="$(cd "$(dirname "$0")" && pwd)"
server_pids=()
server_names=()

cleanup() {
    trap - EXIT INT TERM
    for pid in "${server_pids[@]}"; do
        kill "$pid" 2>/dev/null || true
    done
    for pid in "${server_pids[@]}"; do
        wait "$pid" 2>/dev/null || true
    done
}
trap cleanup EXIT
trap 'exit 130' INT
trap 'exit 143' TERM

command -v dotnet >/dev/null
command -v nc >/dev/null
for port in 10110 10120 10130 10140; do
    if nc -z -w 1 127.0.0.1 "$port" 2>/dev/null; then
        echo "端口 $port 已被占用，请先停止现有服务器。" >&2
        exit 1
    fi
done

dotnet build "$server_root/02_Library/Violet_Servers.slnx" --nologo --disable-build-servers -m:1 -v minimal
log_dir="$(mktemp -d "${TMPDIR:-/tmp}/violet-servers.XXXXXX")"
echo "日志目录：$log_dir"

start_server() {
    local folder="$1" name="$2" port="$3" pid attempt
    (
        cd "$server_root/01_Servers/$folder"
        exec dotnet "bin/Debug/net10.0/$name.dll"
    ) >"$log_dir/$name.log" 2>&1 &
    pid=$!
    server_pids+=("$pid")
    server_names+=("$name")
    for ((attempt=0; attempt<150; attempt++)); do
        if ! kill -0 "$pid" 2>/dev/null; then
            echo "$name 启动失败：" >&2
            cat "$log_dir/$name.log" >&2
            exit 1
        fi
        if nc -z -w 1 127.0.0.1 "$port" 2>/dev/null; then
            echo "$name 已监听端口 $port（PID $pid）"
            return
        fi
        sleep 0.2
    done
    echo "$name 启动超时，请查看 $log_dir/$name.log" >&2
    exit 1
}

start_server 01_CenterServer CenterServer 10110
start_server 02_LoginServer LoginServer 10120
start_server 03_GameServer GameServer 10130
start_server 04_GateServer GateServer 10140
echo "四个服务器已启动，按 Ctrl+C 全部停止。"

while true; do
    for ((i=0; i<${#server_pids[@]}; i++)); do
        if ! kill -0 "${server_pids[$i]}" 2>/dev/null; then
            echo "${server_names[$i]} 已退出，停止其他服务器。请查看 $log_dir" >&2
            exit 1
        fi
    done
    sleep 1
done
