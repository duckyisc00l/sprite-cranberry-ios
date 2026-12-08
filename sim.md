SUMMARY: FAIL. launched, NOT running, crash reports 0, steps 12 ok / 0 failed, expects 0 passed / 0 failed

app: com.duckyisc00l.spritecranberry (ThirstiestTimeOfTheYearReimagined)
simulator: iPhone SE 8D5449CF-92D0-4211-A0C8-55CFF17BD35E
Mach-O 64-bit executable x86_64
com.duckyisc00l.spritecranberry: 7036
launched (try 1)
## input steps
input tool: axe 1.6.0
screen: 375x667 points (steps may give X and Y in points or as 50%)
shot 0-menu
hold 135 352 0.4s
shot 1-level
swipe 115,150 -> 195,150
swipe 115,150 -> 195,150
swipe 115,150 -> 195,150
shot 2-walked
swipe 185,430 -> 185,560
swipe 185,430 -> 185,560
shot 3-looked
swipe 150,450 -> 230,450
shot 4-looked-up
hold 82 582 0.3s
shot 5-use
hold 59 502 0.3s
shot 6-take
shot 7-later
hold 346 35 0.3s
shot 8-menu-switches
hold 350 587 0.3s
shot 9-graphics-low
hold 135 352 0.4s
shot 10-level-low
recording: sim-steps.mp4, sim-steps.gif, sim-sheet.png (contact sheet; frames: 24 from recording)
RESULT: NOT running after 60s (crashed or quit)
## first distinct errors (app output, then system log)
sim-console.log:61: The referenced script on this Behaviour (Game Object 'Point Light') is missing!   [x156 similar]
sim-applog.log:23: [com.apple.os_debug_log:] assertion failed: 24G830 22F77: libxpc.dylib + 65538 [E086BB89-6564-32D7-BC95-9DEFC1A6777D]: 0x7d
sim-applog.log:170: [com.apple.coreaudio:SpatialMgr] SpatializationManager.cpp:1433  Could not load preset file, invalid model/product name!
sim-applog.log:196: (libCoreFSCache.dylib) fopen failed for data file: errno = 2 (No such file or directory)   [x2 similar]
sim-applog.log:197: (libCoreFSCache.dylib) Errors found! Invalidating cache...   [x2 similar]
sim-applog.log:225: (libMobileGestalt.dylib) Failed to copyDeviceTreeProperty(IODeviceTree:/arm-io soc-generation)
sim-applog.log:226: (libMobileGestalt.dylib) Failed to get current SOC Generation string
sim-applog.log:245: [com.apple.UIKit:EventBus] Event Timing Profile for Touch: not found, path="/System/Library/EventTimingProfiles/Sim.Touch.plist"
sim-applog.log:246: [com.apple.UIKit:EventBus] Event Timing Profile for Pencil: not found, path="/System/Library/EventTimingProfiles/Sim.Pencil.plist"
sim-applog.log:369: [com.apple.network:activity] <nw_activity 50:1 [AFC93498-1B08-479E-AEA6-0C6F06CE0BC2] (global parent) (reporting strategy default) complete (reason failure)> complete with reason 3 (failure), duration 61114ms
sim-applog.log:370: [com.apple.network:activity] <nw_activity 50:2 [CED16FC4-8331-48BC-975A-7403D856BE27] (reporting strategy default) complete (reason failure)> complete with reason 3 (failure), duration 61114ms
sim-applog.log:371: [com.apple.network:activity] Unsetting the global parent activity <nw_activity 50:1 [AFC93498-1B08-479E-AEA6-0C6F06CE0BC2] (global parent) (reporting strategy default) complete (reason failure)>
## last lines of the app's output
    [ALLOC_BUCKET]
      Large Block size 4.0 MB
      Used Block count 1
      Peak Allocated bytes 1.8 MB
    [ALLOC_TYPETREE_MAIN]
      Peak usage frame count: [16.0 KB-32.0 KB]: 37519 frames
      Requested Block Size 2.0 MB
      Peak Block count 1
      Peak Allocated memory 29.4 KB
      Peak Large allocation bytes 0 B
    [ALLOC_TYPETREE_THREAD]
      Peak usage frame count: [4.0 KB-8.0 KB]: 37519 frames
      Requested Block Size 2.0 MB
      Peak Block count 1
      Peak Allocated memory 7.5 KB
      Peak Large allocation bytes 0 B
[ALLOC_PROFILER]
  Peak usage frame count: [256.0 KB-0.5 MB]: 37518 frames, [32.0 MB-64.0 MB]: 1 frames
  Requested Block Size 16.0 MB
  Peak Block count 3
  Peak Allocated memory 33.3 MB
  Peak Large allocation bytes 0 B
    [ALLOC_PROFILER_BUCKET]
      Large Block size 4.0 MB
      Used Block count 1
      Peak Allocated bytes 64.7 KB
##utp:{"type":"MemoryLeaks","version":2,"phase":"Immediate","time":1796760597997,"processId":7036,"allocatedMemory":4803832,"memoryLabels":[{"Default":-96},{"Permanent":-56},{"NewDelete":3075120},{"Thread":288},{"Manager":9059},{"GfxDevice":1064},{"Animation":896},{"Serialization":508},{"JobScheduler":115792},{"ScriptingNativeRuntime":1533920},{"Renderer":18644},{"File":1312},{"String":31},{"DynamicArray":20912},{"HashMap":2304},{"PoolAlloc":56},{"VR":1760},{"SceneLoad":288},{"NativeArray":21382},{"Subsystems":96},{"Baselib":16},{"EditorGui":408},{"CoreBusinessMetrics":128}]}
IL2CPP Free after allocator was destroyed
IL2CPP Free after allocator was destroyed
IL2CPP Free after allocator was destroyed
IL2CPP Free after allocator was destroyed
IL2CPP Free after allocator was destroyed
IL2CPP Free after allocator was destroyed
IL2CPP Free after allocator was destroyed
IL2CPP Free after allocator was destroyed
IL2CPP Free after allocator was destroyed
IL2CPP Free after allocator was destroyed
IL2CPP Free after allocator was destroyed
IL2CPP Free after allocator was destroyed
IL2CPP Free after allocator was destroyed
## app's system log (last lines, full in sim-applog.log)
2026-12-08 20:08:22.791 Df ThirstiestTimeOfTheYearReimagined[7036:64f5] [com.apple.UIKit:EventDispatch] Evaluating dispatch of UIEvent: 0x600003b482a0; type: 0; subtype: 0; backing type: 11; shouldSend: 0; ignoreInteractionEvents: 0, systemGestureStateChange: 1
2026-12-08 20:08:22.791 Df ThirstiestTimeOfTheYearReimagined[7036:64f5] [com.apple.UIKit:EventDispatch] Evaluating dispatch of UIEvent: 0x600003b482a0; type: 0; subtype: 0; backing type: 11; shouldSend: 1; ignoreInteractionEvents: 0, systemGestureStateChange: 0
2026-12-08 20:08:22.792 Df ThirstiestTimeOfTheYearReimagined[7036:64f5] [com.apple.UIKit:EventDispatch] Sending UIEvent type: 0; subtype: 0; to windows: 1
2026-12-08 20:08:22.792 Df ThirstiestTimeOfTheYearReimagined[7036:64f5] [com.apple.UIKit:EventDispatch] Sending UIEvent type: 0; subtype: 0; to window: <UIWindow: 0x10407cc40>; contextId: 0x296F2C0A
2026-12-08 20:09:25.946 Df ThirstiestTimeOfTheYearReimagined[7036:64f5] [com.apple.KeyboardArbiter:Client] TX focusApplication (peekAppEvent) stealKB:Y scene:com.duckyisc00l.spritecranberry-default
2026-12-08 20:09:25.946 Df ThirstiestTimeOfTheYearReimagined[7036:64f5] [com.apple.UIKit:EventDispatch] Evaluating dispatch of UIEvent: 0x600003b482a0; type: 0; subtype: 0; backing type: 11; shouldSend: 1; ignoreInteractionEvents: 0, systemGestureStateChange: 0
2026-12-08 20:09:25.946 Df ThirstiestTimeOfTheYearReimagined[7036:64f5] [com.apple.UIKit:EventDispatch] Sending UIEvent type: 0; subtype: 0; to windows: 1
2026-12-08 20:09:25.946 Df ThirstiestTimeOfTheYearReimagined[7036:64f5] [com.apple.UIKit:EventDispatch] Sending UIEvent type: 0; subtype: 0; to window: <UIWindow: 0x10407cc40>; contextId: 0x296F2C0A
2026-12-08 20:09:26.191 Df ThirstiestTimeOfTheYearReimagined[7036:64f5] [com.apple.UIKit:EventDispatch] Evaluating dispatch of UIEvent: 0x600003b482a0; type: 0; subtype: 0; backing type: 11; shouldSend: 0; ignoreInteractionEvents: 0, systemGestureStateChange: 1
2026-12-08 20:09:26.940 Df ThirstiestTimeOfTheYearReimagined[7036:64f5] [com.apple.UIKit:EventDispatch] Evaluating dispatch of UIEvent: 0x600003b482a0; type: 0; subtype: 0; backing type: 11; shouldSend: 1; ignoreInteractionEvents: 0, systemGestureStateChange: 0
2026-12-08 20:09:26.941 Df ThirstiestTimeOfTheYearReimagined[7036:64f5] [com.apple.UIKit:EventDispatch] Sending UIEvent type: 0; subtype: 0; to windows: 1
2026-12-08 20:09:26.941 Df ThirstiestTimeOfTheYearReimagined[7036:64f5] [com.apple.UIKit:EventDispatch] Sending UIEvent type: 0; subtype: 0; to window: <UIWindow: 0x10407cc40>; contextId: 0x296F2C0A
2026-12-08 20:09:56.541 Df ThirstiestTimeOfTheYearReimagined[7036:64f5] [com.apple.KeyboardArbiter:Client] TX focusApplication (peekAppEvent) stealKB:Y scene:com.duckyisc00l.spritecranberry-default
2026-12-08 20:09:56.541 Df ThirstiestTimeOfTheYearReimagined[7036:64f5] [com.apple.UIKit:EventDispatch] Evaluating dispatch of UIEvent: 0x600003b482a0; type: 0; subtype: 0; backing type: 11; shouldSend: 1; ignoreInteractionEvents: 0, systemGestureStateChange: 0
2026-12-08 20:09:56.541 Df ThirstiestTimeOfTheYearReimagined[7036:64f5] [com.apple.UIKit:EventDispatch] Sending UIEvent type: 0; subtype: 0; to windows: 1
2026-12-08 20:09:56.541 Df ThirstiestTimeOfTheYearReimagined[7036:64f5] [com.apple.UIKit:EventDispatch] Sending UIEvent type: 0; subtype: 0; to window: <UIWindow: 0x10407cc40>; contextId: 0x296F2C0A
2026-12-08 20:09:56.608 Df ThirstiestTimeOfTheYearReimagined[7036:64f5] [com.apple.UIKit:EventDispatch] Evaluating dispatch of UIEvent: 0x600003b482a0; type: 0; subtype: 0; backing type: 11; shouldSend: 0; ignoreInteractionEvents: 0, systemGestureStateChange: 1
2026-12-08 20:09:56.897 Df ThirstiestTimeOfTheYearReimagined[7036:64f5] [com.apple.coreaudio:aurioc]            AURemoteIO.cpp:1697  Stopping AURemoteIO(0x10585e240)
2026-12-08 20:09:56.900 Df ThirstiestTimeOfTheYearReimagined[7036:9918] [com.apple.coreaudio:aqme]            AQMEIO_HAL.cpp:2738  FetchAndLogFrameSize GetCurrentIOBufferFrameSize deviceID=95, frame size is 512
2026-12-08 20:09:56.907 Df ThirstiestTimeOfTheYearReimagined[7036:9918] [com.apple.coreaudio:aqme]              AQIONode.cpp:625   client <RemoteIOClient@0x103842600(@0x1038428a0); output; [7036]> is NOT Now Playing eligible
2026-12-08 20:09:56.908 Df ThirstiestTimeOfTheYearReimagined[7036:9918] [com.apple.coreaudio:aqme]  MEDeviceStreamClient.cpp:491   AQME Default-InputOutput: client stopping: <RemoteIOClient@0x103842600(@0x1038428a0); output; [7036]>; running count now 1
2026-12-08 20:09:56.911 Df ThirstiestTimeOfTheYearReimagined[7036:64f5] [com.apple.coreaudio:aurioc]            AURemoteIO.cpp:1697  Stopping AURemoteIO(0x10585e240)
2026-12-08 20:09:56.935 Df ThirstiestTimeOfTheYearReimagined[7036:64f5] [com.apple.coreaudio:aurioc]            AURemoteIO.cpp:1697  Stopping AURemoteIO(0x10585e240)
2026-12-08 20:09:57.841 Df ThirstiestTimeOfTheYearReimagined[7036:64f5] [com.apple.CoreAnalytics:client] Entering exit handler.
2026-12-08 20:09:57.841 Df ThirstiestTimeOfTheYearReimagined[7036:64f5] [com.apple.CoreAnalytics:client] Exiting exit handler.
## where the time went
+0s start
+158s simulator booted by prep.sh
+180s signed
+180s booted, home screen up
+222s installed
+229s launched
+403s watched 60s
+403s input tool ready
+1303s steps done
+1421s recording turned into GIF and contact sheet
+1448s logs read, done
### prep.sh (background, from job start)
[+3s] AXe ready: 1.6.0
[+16s] simulator 8D5449CF-92D0-4211-A0C8-55CFF17BD35E: booting
[+94s] Pillow ready
[+270s] simulator booted
[+281s] frames.swift compiled
[+281s] all ready
