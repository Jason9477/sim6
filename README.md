# Agent Office

A first person office, made with Unity 6000.7.1f1 (URP). You are the boss, and everyone who works there is a Claude agent.

## Open it

1. Install [Git LFS](https://git-lfs.com) first, then clone this repository. The models and textures are about 1.7 GB.
2. Open the folder in Unity 6000.7.1f1 and load `Assets/Scenes/Office.unity`.
3. The staff come from a separate program, `agent-office`. Start its `server.py`, then press Play. Without it the office is empty.

Move with WASD, look with the mouse, and press F to use things and talk to people.

## Work on it

- The office is built by code in `Assets/Editor/OfficeBuilder`. Change that code, not the scene. `OfficeBuild.Pieces()` and then `OfficeBuild.Scene()` build it again, and after that the light has to be baked.
- One branch per job, named after who does it, such as `jay/blinds`. Everything is reviewed and tested in Unity before it goes to `main`.

## Models from others

People and animations: Microsoft Rocketbox, MIT license. Furniture and materials: Poly Haven, CC0. See the notes in `Assets/ThirdParty`.

## To do

See [TODO.md](TODO.md) (in Chinese). Jobs and rules for everyone who works on the code are in [Tasks](Tasks/RULES.md).

## 2026-12-29 開發紀錄 · ChatGPT

本次由 ChatGPT 撰寫與整合。既有員工的作品保留在原分支，城市整合使用 Kai 的街道資料與 Jack 的交通、行人、飛行和鳥群模擬。

### 遊戲功能

- 辦公室加入豪華材質、主管桌與更新後的烘焙燈光。保留先前的捲簾、升降桌、檯燈、咖啡和電話流程。
- 窗外建立道路、路口、建築立面、樹木、路燈與屋頂，並接上車流、行人、飛機、直升機和鳥群。城市在執行時建立，交通使用共用網格與繪製批次。
- 員工遇到主管會打招呼。附近有空的同事也會交談，具有距離、視線與冷卻時間限制。行走使用導航避障，降低互相穿插的機會。
- 開會時部分員工從座位帶筆電到會議室，散會後帶回。按 T 輸入主管發言，Enter 送出，Esc 取消。會議對話框提供 Dismiss 按鈕，選單也可解散會議。
- 會議大螢幕顯示最新對話、發言者活動與工作畫面。工作室白板顯示成員狀態、任務與最近討論。
- 按 F8 開關團隊狀態面板，可查看每人的活動、任務、細節與最近更新時間。等待核准和錯誤狀態排在前面。Vicky 負責辦公室協調與進度追蹤。
- 員工螢幕使用實際工具事件、檔案內容、終端輸出與公開網頁資訊。近距離畫面由服務透過獨立瀏覽器呈現；無畫面時顯示真實狀態與任務。可能含憑證的內容會遮蔽。畫面是依工作資料呈現的介面，不是擷取員工整個桌面。
- 走路、距離判斷與狀態刷新由遊戲處理。同事交談、工作討論與會議回覆透過員工各自的對話代理產生。每人有獨立且可延續的對話記憶，並取得實際工作紀錄。對話代理沒有工具權限，與正在執行程式工作的代理分開，避免打斷編輯。附近交談有視線、距離、同時交談人數與冷卻限制。

### 啟動與建置

- Unity 版本為 6000.7.1f1。開啟 `Assets/Scenes/Office.unity` 後按 Play。
- 員工服務位於另外的 `agent-office` 專案。新版會議發言和進度協調需要載入新版 `server.py`。重啟會中斷現有工作階段，請先讓工作完成。
- GitHub CLI `gh` 已安裝並登入本機帳號。各員工使用自己的工作分支，合併前需審查。
- 執行版本保留執行時使用的 Lit 和 Unlit 材質，避免建置時裁掉必要著色器。建置會略過場景未使用的著色器變體。
- Unity 選單 `Office > Build macOS Player` 會將 macOS 版本輸出到專案旁的 `Builds/AgentOffice.app`。預設解析度為 2560×1440。員工功能仍需本機服務連線。

### 驗證與限制

- 已檢查 C# 編譯、Python 語法、對話路由、冷卻限制、代理隔離與敏感內容遮蔽。實際碰撞手感、會議全流程與所有員工螢幕仍需在 Unity 中逐項確認。
- 即時網頁與程式畫面需要員工服務及本機瀏覽器。服務離線時僅顯示遊戲最後收到的狀態。
- 建置與遊戲執行結果請參考本紀錄後續的驗證項目。

### 停止紀錄 · ChatGPT

依使用者指示停止所有後續開發與測試。macOS 建置成功，啟動測試確認辦公室、城市與攝影機物件存在。最後一次渲染檢查的影像只顯示天空與文字，場景幾何未正常顯示，原因尚未確認，畫面問題仍待處理。員工服務尚未重啟，因此新版代理對話與會議端點尚未在現有服務中驗證。此次修改由 ChatGPT 撰寫與整合。
