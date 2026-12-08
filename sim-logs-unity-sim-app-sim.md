SUMMARY: FAIL. launched, NOT running, crash reports 0, steps 12 ok / 0 failed, expects 0 passed / 0 failed

app: com.duckyisc00l.spritecranberry (ThirstiestTimeOfTheYearReimagined)
simulator: iPhone SE 8D5449CF-92D0-4211-A0C8-55CFF17BD35E
Mach-O 64-bit executable x86_64
com.duckyisc00l.spritecranberry: 10222
launched (try 1)
## input steps
input tool: axe 1.6.0
screen: 375x667 points (steps may give X and Y in points or as 50%)
shot 0-menu
hold 135 430 0.4s
shot 1-level
swipe 290,560 -> 200,560
swipe 290,560 -> 200,560
swipe 290,560 -> 200,560
shot 2-walked
swipe 190,200 -> 190,90
swipe 190,200 -> 190,90
shot 3-looked
swipe 150,200 -> 230,200
shot 4-looked-up
hold 293 85 0.3s
shot 5-use
hold 316 165 0.3s
shot 6-take
shot 7-later
hold 29 632 0.3s
shot 8-menu-switches
hold 25 80 0.3s
shot 9-graphics-low
hold 135 430 0.4s
shot 10-level-low
recording: sim-steps.mp4, sim-steps.gif, sim-sheet.png (contact sheet; frames: 24 from recording)
RESULT: NOT running after 60s (crashed or quit)
## first distinct errors (app output, then system log)
sim-console.log:47: The referenced script on this Behaviour (Game Object 'Point Light') is missing!   [x21 similar]
sim-applog.log:38: [com.apple.os_debug_log:] assertion failed: 24G830 22F77: libxpc.dylib + 65538 [E086BB89-6564-32D7-BC95-9DEFC1A6777D]: 0x7d
sim-applog.log:169: [com.apple.coreaudio:SpatialMgr] SpatializationManager.cpp:1433  Could not load preset file, invalid model/product name!
sim-applog.log:220: (libCoreFSCache.dylib) fopen failed for data file: errno = 2 (No such file or directory)   [x2 similar]
sim-applog.log:221: (libCoreFSCache.dylib) Errors found! Invalidating cache...   [x2 similar]
sim-applog.log:249: (libMobileGestalt.dylib) Failed to copyDeviceTreeProperty(IODeviceTree:/arm-io soc-generation)
sim-applog.log:250: (libMobileGestalt.dylib) Failed to get current SOC Generation string
sim-applog.log:274: [com.apple.UIKit:EventBus] Event Timing Profile for Touch: not found, path="/System/Library/EventTimingProfiles/Sim.Touch.plist"
sim-applog.log:275: [com.apple.UIKit:EventBus] Event Timing Profile for Pencil: not found, path="/System/Library/EventTimingProfiles/Sim.Pencil.plist"
sim-applog.log:387: [com.apple.network:activity] <nw_activity 50:1 [E6A8FEE7-57B2-4705-8ED8-4FEDD0A179BC] (global parent) (reporting strategy default) complete (reason failure)> complete with reason 3 (failure), duration 82073ms
sim-applog.log:388: [com.apple.network:activity] <nw_activity 50:2 [2A354058-BCC0-40C1-9C40-F4B7C8606A3B] (reporting strategy default) complete (reason failure)> complete with reason 3 (failure), duration 82073ms
sim-applog.log:389: [com.apple.network:activity] Unsetting the global parent activity <nw_activity 50:1 [E6A8FEE7-57B2-4705-8ED8-4FEDD0A179BC] (global parent) (reporting strategy default) complete (reason failure)>
## last lines of the app's output
    [ALLOC_BUCKET]
      Large Block size 4.0 MB
      Used Block count 1
      Peak Allocated bytes 1.2 MB
    [ALLOC_TYPETREE_MAIN]
      Peak usage frame count: [16.0 KB-32.0 KB]: 2505 frames
      Requested Block Size 2.0 MB
      Peak Block count 1
      Peak Allocated memory 24.2 KB
      Peak Large allocation bytes 0 B
    [ALLOC_TYPETREE_THREAD]
      Peak usage frame count: [4.0 KB-8.0 KB]: 2505 frames
      Requested Block Size 2.0 MB
      Peak Block count 1
      Peak Allocated memory 7.5 KB
      Peak Large allocation bytes 0 B
[ALLOC_PROFILER]
  Peak usage frame count: [256.0 KB-0.5 MB]: 2504 frames, [32.0 MB-64.0 MB]: 1 frames
  Requested Block Size 16.0 MB
  Peak Block count 3
  Peak Allocated memory 33.3 MB
  Peak Large allocation bytes 0 B
    [ALLOC_PROFILER_BUCKET]
      Large Block size 4.0 MB
      Used Block count 1
      Peak Allocated bytes 64.7 KB
##utp:{"type":"MemoryLeaks","version":2,"phase":"Immediate","time":1796755904176,"processId":10222,"allocatedMemory":4724037,"memoryLabels":[{"Default":-96},{"Permanent":-56},{"NewDelete":3077600},{"Thread":288},{"Manager":8987},{"GfxDevice":560},{"Animation":896},{"Serialization":508},{"JobScheduler":47440},{"ScriptingNativeRuntime":1533920},{"Renderer":18644},{"File":56},{"DynamicArray":20912},{"HashMap":2304},{"PoolAlloc":56},{"VR":1760},{"NativeArray":9610},{"Subsystems":96},{"Baselib":16},{"EditorGui":408},{"CoreBusinessMetrics":128}]}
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
2026-12-08 18:51:37.287 E  ThirstiestTimeOfTheYearReimagined[10222:8a6a] [com.apple.coreaudio:AMCP]  70659          HALC_ProxyIOContext.cpp:1622  HALC_ProxyIOContext::IOWorkLoop: skipping cycle due to overload
2026-12-08 18:51:39.416 E  ThirstiestTimeOfTheYearReimagined[10222:8a6a] [com.apple.coreaudio:AMCP]  70659          HALC_ProxyIOContext.cpp:1622  HALC_ProxyIOContext::IOWorkLoop: skipping cycle due to overload
2026-12-08 18:51:39.470 E  ThirstiestTimeOfTheYearReimagined[10222:8a6a] [com.apple.coreaudio:AMCP]  70659          HALC_ProxyIOContext.cpp:1622  HALC_ProxyIOContext::IOWorkLoop: skipping cycle due to overload
2026-12-08 18:51:40.209 E  ThirstiestTimeOfTheYearReimagined[10222:8a6a] [com.apple.coreaudio:AMCP]  70659          HALC_ProxyIOContext.cpp:1622  HALC_ProxyIOContext::IOWorkLoop: skipping cycle due to overload
2026-12-08 18:51:41.879 E  ThirstiestTimeOfTheYearReimagined[10222:8a6a] [com.apple.coreaudio:AMCP]  70659          HALC_ProxyIOContext.cpp:1622  HALC_ProxyIOContext::IOWorkLoop: skipping cycle due to overload
2026-12-08 18:51:41.880 E  ThirstiestTimeOfTheYearReimagined[10222:8a6a] [com.apple.coreaudio:AMCP]  70659          HALC_ProxyIOContext.cpp:1622  HALC_ProxyIOContext::IOWorkLoop: skipping cycle due to overload
2026-12-08 18:51:42.310 A  ThirstiestTimeOfTheYearReimagined[10222:9c46] (CoreFoundation) Updating Key-Value Observers Of Preferences
2026-12-08 18:51:42.505 Df ThirstiestTimeOfTheYearReimagined[10222:877c] [com.apple.KeyboardArbiter:Client] TX focusApplication (peekAppEvent) stealKB:Y scene:com.duckyisc00l.spritecranberry-default
2026-12-08 18:51:42.611 Df ThirstiestTimeOfTheYearReimagined[10222:877c] [com.apple.UIKit:EventDispatch] Evaluating dispatch of UIEvent: 0x600003b34a80; type: 0; subtype: 0; backing type: 11; shouldSend: 1; ignoreInteractionEvents: 0, systemGestureStateChange: 0
2026-12-08 18:51:42.612 Df ThirstiestTimeOfTheYearReimagined[10222:877c] [com.apple.UIKit:EventDispatch] Sending UIEvent type: 0; subtype: 0; to windows: 1
2026-12-08 18:51:42.614 Df ThirstiestTimeOfTheYearReimagined[10222:877c] [com.apple.UIKit:EventDispatch] Sending UIEvent type: 0; subtype: 0; to window: <UIWindow: 0x10ebfb9a0>; contextId: 0x5BC16CC6
2026-12-08 18:51:42.617 Df ThirstiestTimeOfTheYearReimagined[10222:877c] [com.apple.UIKit:EventDispatch] Evaluating dispatch of UIEvent: 0x600003b34a80; type: 0; subtype: 0; backing type: 11; shouldSend: 1; ignoreInteractionEvents: 0, systemGestureStateChange: 0
2026-12-08 18:51:42.617 Df ThirstiestTimeOfTheYearReimagined[10222:877c] [com.apple.UIKit:EventDispatch] Sending UIEvent type: 0; subtype: 0; to windows: 1
2026-12-08 18:51:42.617 Df ThirstiestTimeOfTheYearReimagined[10222:877c] [com.apple.UIKit:EventDispatch] Sending UIEvent type: 0; subtype: 0; to window: <UIWindow: 0x10ebfb9a0>; contextId: 0x5BC16CC6
2026-12-08 18:51:43.360 Df ThirstiestTimeOfTheYearReimagined[10222:877c] [com.apple.coreaudio:aurioc]            AURemoteIO.cpp:1697  Stopping AURemoteIO(0x10f07c040)
2026-12-08 18:51:43.368 Df ThirstiestTimeOfTheYearReimagined[10222:b127] [com.apple.coreaudio:aqme]            AQMEIO_HAL.cpp:2738  FetchAndLogFrameSize GetCurrentIOBufferFrameSize deviceID=95, frame size is 512
2026-12-08 18:51:43.384 E  ThirstiestTimeOfTheYearReimagined[10222:b127] [com.apple.coreaudio:aqme]                AQMEIO.cpp:201   timed out after 0.012s (13013 13014); suspension count=0 (IOSuspensions: )
2026-12-08 18:51:43.428 Df ThirstiestTimeOfTheYearReimagined[10222:b127] [com.apple.coreaudio:aqme]              AQIONode.cpp:625   client <RemoteIOClient@0x11002f800(@0x11002faa0); output; [10222]> is NOT Now Playing eligible
2026-12-08 18:51:43.428 Df ThirstiestTimeOfTheYearReimagined[10222:b127] [com.apple.coreaudio:aqme]  MEDeviceStreamClient.cpp:491   AQME Default-InputOutput: client stopping: <RemoteIOClient@0x11002f800(@0x11002faa0); output; [10222]>; running count now 1
2026-12-08 18:51:43.440 Df ThirstiestTimeOfTheYearReimagined[10222:877c] [com.apple.coreaudio:aurioc]            AURemoteIO.cpp:1697  Stopping AURemoteIO(0x10f07c040)
2026-12-08 18:51:43.508 Df ThirstiestTimeOfTheYearReimagined[10222:877c] [com.apple.coreaudio:aurioc]            AURemoteIO.cpp:1697  Stopping AURemoteIO(0x10f07c040)
2026-12-08 18:51:44.035 E  ThirstiestTimeOfTheYearReimagined[10222:8a6a] [com.apple.coreaudio:AMCP]  70659          HALC_ProxyIOContext.cpp:1622  HALC_ProxyIOContext::IOWorkLoop: skipping cycle due to overload
2026-12-08 18:51:44.112 E  ThirstiestTimeOfTheYearReimagined[10222:8a6a] [com.apple.coreaudio:AMCP]  70659          HALC_ProxyIOContext.cpp:1622  HALC_ProxyIOContext::IOWorkLoop: skipping cycle due to overload
2026-12-08 18:51:44.201 Df ThirstiestTimeOfTheYearReimagined[10222:877c] [com.apple.CoreAnalytics:client] Entering exit handler.
2026-12-08 18:51:44.201 Df ThirstiestTimeOfTheYearReimagined[10222:877c] [com.apple.CoreAnalytics:client] Exiting exit handler.
## where the time went
+0s start
+223s simulator booted by prep.sh
+283s signed
+283s booted, home screen up
+347s installed
+370s launched
+473s watched 60s
+474s input tool ready
+636s steps done
+711s recording turned into GIF and contact sheet
+722s logs read, done
### prep.sh (background, from job start)
[+2s] AXe ready: 1.6.0
[+21s] simulator 8D5449CF-92D0-4211-A0C8-55CFF17BD35E: booting
[+110s] Pillow ready
[+325s] frames.swift compile failed (run.sh uses 'swift' instead)
[+360s] simulator booted
[+360s] all ready
