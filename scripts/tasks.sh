#!/bin/bash

# Script thực hiện các tác vụ chuẩn cho dự án FarmingGame (Unity 6 URP + .NET 8 C# Core)

set -euo pipefail

ROOT_DIR="$(dirname "$(realpath "$0")")/.."
APP_DIR="$ROOT_DIR/app"
DOTNET_SLN="$APP_DIR/DotNet~/FarmingGame.sln"

function setup() {
    echo "Thiết lập môi trường dự án FarmingGame (.NET 8 C# Core & Unity 6 URP)..."
    dotnet restore "$DOTNET_SLN" --nologo
}

function build() {
    echo "Biên dịch lõi mô phỏng C# FarmingGame.Core & bộ kiểm thử..."
    dotnet build "$DOTNET_SLN" --configuration Release --nologo
}

function test() {
    echo "Chạy kiểm thử tự động xUnit cho tầng lõi C# (FarmingGame.Core)..."
    dotnet test "$DOTNET_SLN" --configuration Release --nologo --verbosity normal
}

function lint() {
    echo "Kiểm tra cấu trúc dự án và biên dịch nghiêm ngặt (TreatWarningsAsErrors)..."
    node "$ROOT_DIR/scripts/check-structure.cjs"
    dotnet build "$DOTNET_SLN" --configuration Release -warnaserror --nologo
}

function run() {
    if [[ "$OSTYPE" == "darwin"* ]] && [[ -d "/Applications/Unity/Hub/Editor" ]]; then
        UNITY_BIN="$(find /Applications/Unity/Hub/Editor -name "Unity" -path "*/Unity.app/Contents/MacOS/Unity" | sort -V | tail -n 1)"
        if [[ -n "$UNITY_BIN" ]]; then
            echo "Đang mở dự án trong Unity Editor trên macOS: $UNITY_BIN"
            "$UNITY_BIN" -projectPath "$APP_DIR" &
            exit 0
        fi
    fi
    echo "Dự án sử dụng Unity 6 (3D URP). Hãy mở thư mục '$APP_DIR' bằng Unity 6 Editor trên máy Mac/PC của bạn."
    echo "Trên môi trường CLI/Cloud, chạy './scripts/tasks.sh test' để kiểm thử toàn bộ mô phỏng lõi C#."
}

case "${1:-}" in
    setup)
        setup
        ;;
    build)
        build
        ;;
    test)
        test
        ;;
    lint)
        lint
        ;;
    run)
        run
        ;;
    *)
        echo "Sử dụng: $0 {setup|build|test|lint|run}"
        exit 1
        ;;
esac

exit 0
