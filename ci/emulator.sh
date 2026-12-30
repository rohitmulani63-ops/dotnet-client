#!/usr/bin/env bash
# Fork-only check. Prints versions, the RESULT lines and pass or fail.
set -u
echo "Appium $(appium --version)"
echo "uiautomator2 driver $(appium driver list --installed --json 2>/dev/null | python3 -c 'import json,sys; print(json.load(sys.stdin)["uiautomator2"]["version"])')"
echo "Android $(adb shell getprop ro.build.version.release | tr -d '\r'), API $(adb shell getprop ro.build.version.sdk | tr -d '\r')"
dotnet test "$PROJECT" --no-build --configuration Release --framework net8.0 \
  --filter "FullyQualifiedName~KeyPressProof" \
  --logger "trx;LogFileName=result.trx" --results-directory out > test.txt 2>&1
python3 ci/judge.py out/result.trx 5 "$EXPECTED"
