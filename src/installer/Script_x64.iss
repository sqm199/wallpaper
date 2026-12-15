; Inno Setup
; https://jrsoftware.org/isinfo.php

#define MyAppName "Lively Wallpaper"
#define MyAppVersion "2.2.1.4"
#define MyAppPublisher "rocksdanister"
#define MyAppURL "https://github.com/rocksdanister/lively"
#define MyAppExeName "Lively.exe"

[CustomMessages]
english.DeleteEverythigMsgBox=Do you want to delete data folder?
russian.DeleteEverythigMsgBox=Вы хотите удалить папку данных?
spanish.DeleteEverythigMsgBox=¿Desea eliminar la carpeta de datos?
chinese.DeleteEverythigMsgBox=您要删除数据文件夹吗？
korean.DeleteEverythigMsgBox=데이터 폴더를 삭제하시겠습니까?

[Setup]
; 注意：AppId 的值唯一标识此应用程序。请勿在其他应用程序的安装程序中使用相同的 AppId 值。
; （要生成新的 GUID，请在 IDE 中点击 Tools | Generate GUID。）
AppId={{E3E43E1B-DEC8-44BF-84A6-243DBA3F2CB1}}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
;AppVerName={#MyAppName} {#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppPublisherURL={#MyAppURL}
AppSupportURL={#MyAppURL}
AppUpdatesURL={#MyAppURL}
DefaultDirName={autopf}\{#MyAppName}
ArchitecturesInstallIn64BitMode=x64
DisableProgramGroupPage=yes
; 删除以下行以在管理员安装模式下运行（为所有用户安装。）
; lowest - AppData 文件夹，admin - Program Files (x86) 
PrivilegesRequired=lowest
; 启动时询问用户选择哪种 PrivilegesRequired。
PrivilegesRequiredOverridesAllowed=dialog
OutputBaseFilename=lively_installer
SetupIconFile=Icons\appicon_96.ico
Compression=lzma
;Compression=lzma2/ultra64
SolidCompression=yes
WizardStyle=modern
;如果应用程序正在运行，安装程序/卸载程序将通过检查互斥量停止。
AppMutex=LIVELY:DESKTOPWALLPAPERSYSTEM
;https://jrsoftware.org/ishelp/index.php?topic=winvernotes
;Win10 1903 或更高版本
MinVersion=10.0.18362
WizardSmallImageFile=Theme\wizard_small.bmp
WizardImageFile=Theme\wizard_large.bmp
;默认隐藏欢迎页面，微软指南
DisableWelcomePage=no
UninstallDisplayIcon={app}\{#MyAppExeName}

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"; LicenseFile: "License\License.txt";
Name: "russian"; MessagesFile: "compiler:Languages\Russian.isl";
Name: "spanish"; MessagesFile: "compiler:Languages\Spanish.isl";
Name: "japanese"; MessagesFile: "compiler:Languages\Japanese.isl";
Name: "bulgarian"; MessagesFile: "compiler:Languages\Bulgarian.isl";
Name: "catalan"; MessagesFile: "compiler:Languages\Catalan.isl";
Name: "czech"; MessagesFile: "compiler:Languages\Czech.isl";
Name: "dutch"; MessagesFile: "compiler:Languages\Dutch.isl";
Name: "finnish"; MessagesFile: "compiler:Languages\Finnish.isl";
Name: "french"; MessagesFile: "compiler:Languages\French.isl";
Name: "german"; MessagesFile: "compiler:Languages\German.isl";
Name: "hebrew"; MessagesFile: "compiler:Languages\Hebrew.isl";
Name: "hungarian"; MessagesFile: "compiler:Languages\Hungarian.isl";
Name: "italian"; MessagesFile: "compiler:Languages\Italian.isl";
Name: "norwegian"; MessagesFile: "compiler:Languages\Norwegian.isl";
Name: "polish"; MessagesFile: "compiler:Languages\Polish.isl";
Name: "ukrainian"; MessagesFile: "compiler:Languages\Ukrainian.isl";
Name: "turkish"; MessagesFile: "compiler:Languages\Turkish.isl";
Name: "brazilianportuguese"; MessagesFile: "compiler:Languages\BrazilianPortuguese.isl";
Name: "portuguese"; MessagesFile: "compiler:Languages\Portuguese.isl";
Name: "chinese"; MessagesFile: "Languages\ChineseSimplified.isl";
Name: "traditionalchinese"; MessagesFile: "Languages\ChineseTraditional.isl";
Name: "arabic"; MessagesFile: "Languages\Arabic.isl";
Name: "vietnamese"; MessagesFile: "Languages\Vietnamese.isl";
Name: "greek"; MessagesFile: "Languages\Greek.isl";
Name: "indonesian"; MessagesFile: "Languages\Indonesian.isl";
Name: "korean"; MessagesFile: "Languages\Korean.isl";
Name: "swedish"; MessagesFile: "Languages\Swedish.isl";
Name: "serbiancyrillic"; MessagesFile: "Languages\SerbianCyrillic.isl";
Name: "serbianlatin"; MessagesFile: "Languages\SerbianLatin.isl";

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}";

[Registry]
;仅当前用户
Root: HKCU; Subkey: "Software\Microsoft\Windows\CurrentVersion\Run"; ValueType: string; ValueName: "Lively"; ValueData: """{app}\Lively.exe"""; Flags: uninsdeletevalue;

;[UninstallDelete]

[Files]
Source: "VC\VC_redist.x64.exe"; DestDir: {tmp}; Flags: deleteafterinstall
; https://docs.microsoft.com/en-us/windows/apps/windows-app-sdk/deploy-unpackaged-apps
;Source: "WindowsAppRuntime\WindowsAppRuntimeInstall_x86.exe"; DestDir: {tmp}; Flags: deleteafterinstall
; 注意：不要在任何共享系统文件上使用 "Flags: ignoreversion"
Source: "Release\Lively.exe"; DestDir: "{app}"; Flags: ignoreversion;
Source: "Release\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs;
Source: "dotnetcore\windowsdesktop-runtime-9.0.11-win-x64.exe"; DestDir: {tmp}; Flags: deleteafterinstall
Source: "dotnetcore\netcorecheck.exe"; DestDir: {tmp}; Flags: deleteafterinstall

[Icons]
Name: "{autoprograms}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "{cm:LaunchProgram,{#StringChange(MyAppName, '&', '&&')}}"; Flags: nowait postinstall; Check: AutoLaunch 
;skipifsilent
Filename: "{tmp}\VC_redist.x64.exe"; Parameters: /install /quiet /norestart; Check: VCRedistNeedsInstall; StatusMsg: Installing Visual C++ Redistributable...
;Filename: "{tmp}\WindowsAppRuntimeInstall_x86.exe"; Parameters: --quiet; Check: DependencyInstall; Flags: runhidden; StatusMsg: Installing Windows App SDK...
Filename: "{tmp}\windowsdesktop-runtime-9.0.11-win-x64.exe"; Parameters: /install /quiet /norestart; Check: NetCoreNeedsInstall('9.0.11');  StatusMsg: Installing .NET Desktop Runtime 9.0.11...

[Code]
var
  isAlreadyInstalled: Boolean;

// Visual C++ 可再发行组件安装。
// 参考：https://bell0bytes.eu/inno-setup-vc/
type
  INSTALLSTATE = Longint;

  const
  INSTALLSTATE_INVALIDARG = -2;  { 向函数传递了无效参数。 }
  INSTALLSTATE_UNKNOWN = -1;     { 产品既未通告也未安装。 }
  INSTALLSTATE_ADVERTISED = 1;   { 产品已通告但未安装。 }
  INSTALLSTATE_ABSENT = 2;       { 产品是为其他用户安装的。 }
  INSTALLSTATE_DEFAULT = 5;      { 产品是为当前用户安装的。 }

#IFDEF UNICODE
  #DEFINE AW "W"
#ELSE
  #DEFINE AW "A"
#ENDIF

function MsiQueryProductState(szProduct: string): INSTALLSTATE; 
  external 'MsiQueryProductState{#AW}@msi.dll stdcall';

//参考：https://github.com/DomGries/InnoDependencyInstaller
function VCVersionInstalled(const ProductID: string): Boolean;
begin
  Result := MsiQueryProductState(ProductID) = INSTALLSTATE_DEFAULT;
end;

function VCRedistNeedsInstall: Boolean;
begin
  Result := not IsMsiProductInstalled('{36F68A90-239C-34DF-B58C-64B30153CE35}', PackVersionComponents(14, 30, 30704, 0));
end;


// 卸载步骤更改时触发的事件：https://stackoverflow.com/revisions/12645836/1
procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
begin
  // 如果已到达卸载后步骤（卸载成功），则...
  if CurUninstallStep = usPostUninstall then
  begin
    // 询问用户确认删除；如果用户选择 "是"，则...
    if SuppressibleMsgBox(ExpandConstant('{cm:DeleteEverythigMsgBox}')+ ' ' + ExpandConstant('{localappdata}\Lively Wallpaper') + ' ?',
      mbConfirmation, MB_YESNO, IDNO) = IDYES
    then
      // 用户已确认删除。
      begin
        // 删除目录 "C:\Users\<UserName>\AppData\Local\Lively Wallpaper" 及其中的所有内容
        DelTree(ExpandConstant('{localappdata}\Lively Wallpaper'), True, True, True);
      end;
  end;
end;

//卸载之前的安装：https://stackoverflow.com/questions/2000296/inno-setup-how-to-automatically-uninstall-previous-installed-version
//注意：Inno 不会删除文件，它只是覆盖并在文件名不同时保留旧文件..当程序结构变化时可能会累积！
function GetUninstallString(): String;
var
  sUnInstPath: String;
  sUnInstallString: String;
begin
  // 先检查 64 位注册表位置
  sUnInstPath := ExpandConstant('Software\Microsoft\Windows\CurrentVersion\Uninstall\{#emit SetupSetting("AppId")}_is1');
  if not RegQueryStringValue(HKLM, sUnInstPath, 'UninstallString', sUnInstallString) then
    RegQueryStringValue(HKCU, sUnInstPath, 'UninstallString', sUnInstallString);

  // 如果未找到，检查 32 位注册表位置
  if sUnInstallString = '' then
  begin
    sUnInstPath := ExpandConstant('Software\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall\{#emit SetupSetting("AppId")}_is1');
    if not RegQueryStringValue(HKLM, sUnInstPath, 'UninstallString', sUnInstallString) then
      RegQueryStringValue(HKCU, sUnInstPath, 'UninstallString', sUnInstallString);
  end;

  Result := sUnInstallString;
end;


/////////////////////////////////////////////////////////////////////
function IsUpgrade(): Boolean;
begin
  Result := (GetUninstallString() <> '');
end;


/////////////////////////////////////////////////////////////////////
function UnInstallOldVersion(): Integer;
var
  sUnInstallString: String;
  iResultCode: Integer;
begin
// 返回值：
// 1 - 卸载字符串为空
// 2 - 执行 UnInstallString 出错
// 3 - 成功执行 UnInstallString

  // 默认返回值
  Result := 0;
  // 获取旧应用的卸载字符串
  sUnInstallString := GetUninstallString();
  if sUnInstallString <> '' then begin
    sUnInstallString := RemoveQuotes(sUnInstallString);
    if Exec(sUnInstallString, '/VERYSILENT /NORESTART /SUPPRESSMSGBOXES','', SW_HIDE, ewWaitUntilTerminated, iResultCode) then
      begin
        isAlreadyInstalled := True;
        Result := 3;
      end
    else
      begin
      isAlreadyInstalled := True;
      Result := 2;
      end
  end else
    isAlreadyInstalled := False;
    Result := 1;
end;

/////////////////////////////////////////////////////////////////////
procedure CurStepChanged(CurStep: TSetupStep);
begin
  if (CurStep=ssInstall) then
  begin
    if (IsUpgrade()) then
    begin
      UnInstallOldVersion();
    end;
  end;
end;

function ShouldInstallWallpapers: Boolean;
begin
    Result := not isAlreadyInstalled;
end;

//////////////////////////////////////////////////////////////////////
// 卸载程序提示用户是否在继续之前关闭正在运行的 lively。
function InitializeUninstall(): Boolean;
var
  ErrorCode: Integer;
begin
  if CheckForMutexes('LIVELY:DESKTOPWALLPAPERSYSTEM') and
     (SuppressibleMsgBox('Application is running, do you want to close it?',
             mbConfirmation, MB_OKCANCEL, IDOK) = IDOK) then
  begin
    ShellExec('open','taskkill.exe','/f /im {#MyAppExeName}','',SW_HIDE,ewWaitUntilTerminated,ErrorCode);
  end;

  Result := True;
end;
//////////////////////////////////////////////////////////////////////
// 致谢：https://github.com/domgho/InnoDependencyInstaller
// NetCoreCheck 工具用于检测是否安装了特定版本的 .NET Core/.NET 5.0：https://github.com/dotnet/runtime/issues/36479
// 源代码：https://github.com/dotnet/deployment-tools/tree/master/src/clickonce/native/projects/NetCoreCheck
// 下载 netcorecheck.exe：https://go.microsoft.com/fwlink/?linkid=2135256
// 下载 netcorecheck_x64.exe：https://go.microsoft.com/fwlink/?linkid=2135504
function NetCoreNeedsInstall(version: String): Boolean;
var
	netcoreRuntime: String;
	resultCode: Integer;
begin
  // 示例：'Microsoft.NETCore.App', 'Microsoft.AspNetCore.App', 'Microsoft.WindowsDesktop.App'
  netcoreRuntime := 'Microsoft.WindowsDesktop.App'
	Result := not(Exec(ExpandConstant('{tmp}{\}') + 'netcorecheck.exe', netcoreRuntime + ' ' + version, '', SW_HIDE, ewWaitUntilTerminated, resultCode) and (resultCode = 0));
end;

function CmdLineParamNotExists(const Value: string): Boolean;
var
  I: Integer;  
begin
  Result := True;
  for I := 1 to ParamCount do
    if CompareText(ParamStr(I), Value) = 0 then
    begin
      Result := False;
      Exit;
    end;
end;

function AutoLaunch(): Boolean;
begin
 Result := CmdLineParamNotExists('/NOAUTOLAUNCH');
end;
