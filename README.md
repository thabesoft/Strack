# XingZheClient

## 账号登录

- **Method**: `POST`
- **Path**: `/api/v1/login/`

### 请求参数

| 名称 | 值 |
| :-: | :-: |
| account | `手机号` 或 `邮箱` |
| password | query |

### 响应结果

```json
{
  "code": 0,
  "data": {
    "items": [
      {
        "track_id": "123",
        "title": "周末骑行",
        "distance": 25600,
        "speed": 18.5,
        "sport_type": 1,
        "start_time": 1710000000
      }
    ],
    "has_more": true,
    "next_cursor": "..."
  }
}
```

## 发送验证码

- **Method**: `POST`
- **Path**: `/api/v1/mobile/send_sms/`

### 请求参数

| 名称 | 值 | 备注 |
| :-: | :-: | :-: |
| biz_type | `xingzhe_app_login` | 网页请求目前来看是固定的 |
| mobile | `手机号` | 手机号码 |

### 响应结果

```json
{
  "code": 0,
  "data": {},
  "msg": "短信发送成功"
}
```

## 验证码登录

- **Method**: `POST`
- **Path**: `/api/v1/user/mobile/login/`

### 请求参数

| 名称 | 值 |
| :-: | :-: |
| code | `验证码` |
| mobile | `手机号` |
