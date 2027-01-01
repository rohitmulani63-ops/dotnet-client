#!/usr/bin/env bash
# Fork-only check. Prints versions, counts, the RESULT lines and pass or fail.
set -u
echo "Appium $(appium --version)"
echo "uiautomator2 driver $(appium driver list --installed --json 2>/dev/null | python3 -c 'import json,sys; print(json.load(sys.stdin)["uiautomator2"]["version"])')"
echo "Android $(adb shell getprop ro.build.version.release | tr -d '\r'), API $(adb shell getprop ro.build.version.sdk | tr -d '\r')"
dotnet test "$PROJECT" --no-build --configuration Release --framework net8.0 \
  --filter "FullyQualifiedName~BugReportProof" \
  --logger "trx;LogFileName=result.trx" --results-directory out > test.txt 2>&1
# second witness: the command lines that the driver wrote into its own log
lines="$(grep -h 'Building screenrecord process with the command line' appium.log || true)"
echo "driver log: screenrecord commands=$(printf '%s' "$lines" | grep -c 'screenrecord') with --bugreport=$(printf '%s' "$lines" | grep -c -- '--bugreport')"
python3 ci/judge.py out/result.trx 2 "$EXPECTED"
