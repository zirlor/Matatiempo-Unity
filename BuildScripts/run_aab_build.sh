#!/bin/bash
UNITY_EXE="/c/Users/zirow/AppData/Local/Unity/editors/6000.5.0f1/Editor/Unity.exe"
PROJECT_PATH="/c/Users/zirow/source/repos/Matatiempo-Unity"
TIMESTAMP=$(date +%Y%m%d_%H%M%S)
LOG_FILE="$PROJECT_PATH/BuildLogs/UnityBuild_AAB_$TIMESTAMP.log"

echo "=== Unity AAB Build Started: $TIMESTAMP ==="
echo "Unity: $UNITY_EXE"
echo "Project: $PROJECT_PATH"
echo "Log: $LOG_FILE"

"$UNITY_EXE" -batchmode -quit -projectPath "$PROJECT_PATH" -executeMethod BuildAAB.Build -logFile "$LOG_FILE" 2>&1

EXIT_CODE=$?
echo "=== Unity exit code: $EXIT_CODE ==="
echo "$EXIT_CODE" > "$PROJECT_PATH/BuildLogs/build_exit_code_$TIMESTAMP.txt"
