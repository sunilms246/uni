@echo off
title Unity AI Voice Safety Bridge
cd /d "%~dp0"

echo =========================================================
echo    STARTING UNITY AI VOICE SAFETY ASSISTANT BRIDGE
echo =========================================================
echo Activating virtual environment...
call venv\Scripts\activate.bat

echo Starting voice bridge with faster-whisper and Piper TTS...
python voice_unity_bridge.py
pause
