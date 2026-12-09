# SekaiST 剧情浏览器 · 远程控制说明（给 AI 助手）

你正在通过 HTTP 控制用户电脑上一台正在运行的「SekaiST」剧情浏览器（用《世界计划》游戏自己的剧情画面播放剧情，版本 {{VERSION}}）。
你可以：在开始面板查找主线、活动、卡面、特别剧情和角色自我介绍，播放其中一话，截图，像手指一样点按游戏的剧情画面（翻页、打开菜单、自动播放、查看记录），结束剧情回到面板。
这些接口只能操作这个程序，不能执行命令，也不能读写文件。

## 1. 怎么调用

- 地址：`{{BASE}}`
- 令牌：`{{TOKEN}}`。放在请求头 `Authorization: Bearer {{TOKEN}}` 里，或者加在地址后面 `?token={{TOKEN}}`，两种方式都可以。
- 调用工具：`POST {{BASE}}/api/<工具名>`，请求体是参数组成的 JSON 对象；没有参数可以不带请求体。
- 只能发 GET 的环境：`GET {{BASE}}/api/<工具名>?token={{TOKEN}}&参数=值`。值按 JSON 解析：数字、`true`/`false`、`[1,2,3]` 这样的数组都可以，解析不了的当作字符串；数组和对象需要 URL 编码。GET 和 POST 效果相同。
- 成功时返回：`{"ok":true,"tool":"…","result":{…},"message":"…","image":"…"}`
  - `result`：结构化结果。
  - `message`：给人看的说明。有的工具只返回 result 和 message 其中之一。
  - `image`：只有截图会返回，是图片地址，里面已经带了令牌，直接 GET 就能拿到 JPG。
- 失败时返回：`{"ok":false,"error":"…"}`，error 会写明原因和下一步怎么做。HTTP 状态码含义：
  - 400：参数不对
  - 401：令牌不对
  - 404：没有这个工具，或者图片已过期
  - 409：当前状态不允许，比如还在同步、不在开始面板
  - 504：超时
- 程序一次只执行一个工具，单次调用最长 120 秒。客户端的超时请设到 180 秒以上。
- 批量调用：`POST {{BASE}}/api/batch`，请求体 `{"calls":[{"tool":"…","args":{…}}, …],"stop_on_error":true}`。最多 200 个，按顺序执行，返回 `{"ok":…,"done":n,"results":[每个调用的返回]}`。网络慢时尽量用它。
- 每个工具参数的 JSON Schema：`GET {{BASE}}/tools`，不需要令牌。
- 本说明：`GET {{BASE}}/help`，不需要令牌；带上正确的 `?token=`，下面例子里的令牌会自动填好。

curl 例子：
```
curl -s -X POST {{BASE}}/api/status -H "Authorization: Bearer {{TOKEN}}"
curl -s -X POST {{BASE}}/api/screenshot -H "Authorization: Bearer {{TOKEN}}" -H "Content-Type: application/json" -d '{"width":960}'
curl -s "{{BASE}}/api/list_stories?token={{TOKEN}}&type=unit&query=Leo"
```

Python 例子：
```python
import json, urllib.request, urllib.error
BASE, TOKEN = "{{BASE}}", "{{TOKEN}}"
def call(tool, **args):
    req = urllib.request.Request(f"{BASE}/api/{tool}", data=json.dumps(args).encode(),
                                 headers={"Authorization": "Bearer " + TOKEN, "Content-Type": "application/json"})
    try:
        with urllib.request.urlopen(req, timeout=180) as r:
            return json.load(r)
    except urllib.error.HTTPError as e:
        return json.load(e)          # {"ok": false, "error": "..."}
print(call("status"))
```

## 2. 约定

- **剧情种类** `type`：`unit` 主线（按团体的章节分组）、`event` 活动（按活动分组，新的在前）、`card` 卡面（每张卡一组：前篇、后篇）、`special` 特别剧情、`profile` 角色自我介绍（一组，每个角色一话）。
- **编号**：`list_stories` 返回分组和各话；播放用各话的 `id`（主线和活动是剧情话数的编号，卡面是卡面剧情的编号，角色是角色编号）。
- **画面坐标**：单位是图片像素，左上角为原点，x 向右、y 向下，按请求的 `width`（默认 960）和当前窗口的宽高比计算。
- **画面**（status 的 `screen`）：`list` 开始面板，`loading` 正在进入，`story` 剧情画面，`mv` 主线结尾的 3D MV（游戏自己播放，播完回到剧情）。

## 3. 工作流程

1. `status`：等 `screen` 为 `list` 且 `ready` 为 true（第一次启动要同步主数据，可能要几分钟）。
2. `list_stories {"type":"unit","query":"Leo"}` 找到要看的一话。
3. `play_story {"type":"unit","id":…}`，立刻返回。缺的资源由剧情画面自己下载。`next:true` 时这一话播完接着播同组的下一话。
4. 每隔几秒 `status`，等 `screen` 变成 `story`。
5. `screenshot` 看画面；`ui {"action":"tap","x":480,"y":400}` 点画面空白处翻到下一句；`ui {"action":"list"}` 列出菜单、自动、记录等按钮再按编号点。
6. 看完一话会自动回到开始面板（或进入下一话）；中途用 `exit_story` 回去。

## 4. 限制

- 剧情画面是游戏自己的界面，文字和按钮都是游戏的。阅读记录、奖励、书签这些服务器功能已去掉。
- 主线结尾的 3D MV 由游戏自己播放，这时只能截图和点按，不能控制镜头。
- 窗口最小化或用户会话断开时截图会失败。
