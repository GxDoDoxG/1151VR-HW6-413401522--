# 1151VR-HW6-413401522-陳馨宇

github link: https://github.com/GxDoDoxG/1151VR-HW6-413401522--.git
youtube link: https://youtu.be/BpqEDmEzgHk

說明製作流程和相關操作
設計想法:
我把遊戲分成三個階段和最後的 bonus 關。每過一關，東西會掉得比較快，產生得也比較快，炸彈也會變多，bonus關卡是獎勵。
•	第一階段：每 1 秒掉一個，速度 2.5，炸彈 15%
•	第二階段：每 0.75 秒掉一個，速度 3.5，炸彈 30%
•	第三階段：每 0.5 秒掉一個，速度 4.5，炸彈 45%
•	bonus 關：每 0.3 秒掉一個，速度 5.5，沒有炸彈
遇到困難:
if (new Plane(Vector3.up, Vector3.zero).Raycast(ray, out float distance))
用這個決定raycast打到哪裡，以y為0的xz平面去看，然後再判斷是否在平台上移動範圍，在移動到那裏。
遊戲說明: 點擊滑鼠移動鍋子，接水果得分，接到炸彈扣一條命，三條命用完就直接結束，有三階段，和最後的bonus關。
