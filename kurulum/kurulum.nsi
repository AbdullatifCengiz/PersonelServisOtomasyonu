Unicode true
!include "MUI2.nsh"

!define AD "Personel Servis Otomasyonu"
!define KAYIT "Software\Microsoft\Windows\CurrentVersion\Uninstall\PersonelServisOtomasyonu"

Name "${AD}"
OutFile "PersonelServisOtomasyonu-Setup.exe"
InstallDir "$LOCALAPPDATA\Programs\PersonelServisOtomasyonu"
RequestExecutionLevel user

!define MUI_FINISHPAGE_RUN "$INSTDIR\PersonelServisOtomasyonu.exe"
!insertmacro MUI_PAGE_WELCOME
!insertmacro MUI_PAGE_DIRECTORY
!insertmacro MUI_PAGE_INSTFILES
!insertmacro MUI_PAGE_FINISH
!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES
!insertmacro MUI_LANGUAGE "Turkish"

Section
  SetOutPath "$INSTDIR"
  File /r "..\publish\*.*"
  WriteUninstaller "$INSTDIR\Kaldir.exe"
  CreateShortcut "$SMPROGRAMS\${AD}.lnk" "$INSTDIR\PersonelServisOtomasyonu.exe"
  CreateShortcut "$DESKTOP\${AD}.lnk" "$INSTDIR\PersonelServisOtomasyonu.exe"
  WriteRegStr HKCU "${KAYIT}" "DisplayName" "${AD}"
  WriteRegStr HKCU "${KAYIT}" "UninstallString" "$INSTDIR\Kaldir.exe"
SectionEnd

Section "Uninstall"
  RMDir /r "$INSTDIR"
  Delete "$SMPROGRAMS\${AD}.lnk"
  Delete "$DESKTOP\${AD}.lnk"
  DeleteRegKey HKCU "${KAYIT}"
SectionEnd
