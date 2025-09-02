@echo off
setlocal

mkdir "Assets\_Project"
mkdir "Assets\_Project\Art"
mkdir "Assets\_Project\Audio"
mkdir "Assets\_Project\Code\Core"
mkdir "Assets\_Project\Code\Input"
mkdir "Assets\_Project\Code\Camera"
mkdir "Assets\_Project\Code\Characters"
mkdir "Assets\_Project\Code\Combat"
mkdir "Assets\_Project\Code\AI"
mkdir "Assets\_Project\Code\Items"
mkdir "Assets\_Project\Code\Inventory"
mkdir "Assets\_Project\Code\Equipment"
mkdir "Assets\_Project\Code\Quests"
mkdir "Assets\_Project\Code\UI"
mkdir "Assets\_Project\Code\World"
mkdir "Assets\_Project\Code\DevTools"
mkdir "Assets\_Project\Data\Items"
mkdir "Assets\_Project\Data\Skills"
mkdir "Assets\_Project\Data\Enemies"
mkdir "Assets\_Project\Data\Quests"
mkdir "Assets\_Project\Prefabs\Player"
mkdir "Assets\_Project\Prefabs\Enemies"
mkdir "Assets\_Project\Prefabs\UI"
mkdir "Assets\_Project\Prefabs\Props"
mkdir "Assets\_Project\Scenes"

for /f "delims=" %%D in ('dir /ad /b /s Assets\_Project') do (
  if not exist "%%D\.gitkeep" type nul > "%%D\.gitkeep"
)

echo Pastas criadas. Abra o Unity para gerar os .meta.
pause
