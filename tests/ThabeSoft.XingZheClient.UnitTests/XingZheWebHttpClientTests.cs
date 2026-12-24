using System.Net;
using System.Text;
using ThabeSoft.XingZheClient.Activities;
using ThabeSoft.XingZheClient.Http;
using ThabeSoft.XingZheClient.Http.Activities;

namespace ThabeSoft.XingZheClient.UnitTests;


[TestClass]
public class XingZheWebHttpClientTests
{
    //[TestMethod]
    //public async Task SendSmsCodeAsyncAsync()
    //{
    //    using var httpClient = MockJsonResponseHttpClient("");
    //    var xingZheHttpClient = new XingZheHttpClient(httpClient);

    //    var result = await xingZheHttpClient.SendSmsCodeAsync(
    //        SendSmsCodePayloadDto.Create("18012345678"),
    //        TestContext.CancellationToken);

    //    Assert.AreEqual(0, (int)result.Code, result.Message);
    //}

    //[TestMethod]
    //public async Task LoginBySmsCodeAsync()
    //{
    //    using var httpClient = MockJsonResponseHttpClient("");
    //    var xingZheHttpClient = new XingZheHttpClient(httpClient);

    //    var result = await xingZheHttpClient.LoginBySmsCodeAsync(
    //        LoginBySmsCodePayloadDto.Create("18012345678", "123456"),
    //        TestContext.CancellationToken);

    //    Assert.AreEqual(0, (int)result.Code, result.Message);
    //}

    [TestMethod]
    public async Task GetActivitiesAsync()
    {
        using var httpClient = MockJsonResponseHttpMessageHandler.Create("""
            {
              "code": 0,
              "data": {
                "data": [
                  {
                    "id": 100000001,
                    "uuid": "00000000-0000-0000-0000-000000000001",
                    "sport": 3,
                    "sport_detail": 3,
                    "sport_editable": false,
                    "title": "2023-01-01 上午 骑行",
                    "duration": 1536,
                    "distance": 9814,
                    "elevation_gain": 41,
                    "start_time": 0,
                    "thumbnail": "https://cdn.example.com/workout/00000000-0000-0000-0000-000000000001.png!workoutThumb",
                    "tss": 0,
                    "loc_source": 1,
                    "has_cadence": true,
                    "has_heartrate": false,
                    "has_power": false,
                    "credits": 10432,
                    "avg_speed": 22.968,
                    "hidden": 0,
                    "map_hidden": 0,
                    "is_merge": false,
                    "product": 16,
                    "product_name": "Device X",
                    "manufacturer": "Vendor A",
                    "title_city_name": "",
                    "cities": [
                      {
                        "country": "国家 A",
                        "province": "省份 A",
                        "city": "城市 A"
                      }
                    ],
                    "is_segment": false,
                    "slopes_overview": {}
                  },
                  {
                    "id": 100000004,
                    "uuid": "00000000-0000-0000-0000-000000000004",
                    "sport": 3,
                    "sport_detail": 3,
                    "sport_editable": false,
                    "title": "2023-01-01 下午 骑行",
                    "duration": 11399,
                    "distance": 77755,
                    "elevation_gain": 608,
                    "start_time": 592338000,
                    "thumbnail": "https://cdn.example.com/workout/00000000-0000-0000-0000-000000000004.png!workoutThumb",
                    "tss": 0,
                    "loc_source": 1,
                    "has_cadence": true,
                    "has_heartrate": true,
                    "has_power": false,
                    "credits": 94549,
                    "avg_speed": 24.552,
                    "hidden": 0,
                    "map_hidden": 0,
                    "is_merge": false,
                    "product": 16,
                    "product_name": "Device X",
                    "manufacturer": "Vendor A",
                    "title_city_name": "",
                    "cities": [
                      {
                        "country": "国家 A",
                        "province": "省份 A",
                        "city": "城市 A"
                      }
                    ],
                    "is_segment": true,
                    "slopes_overview": {}
                  },
                  {
                    "id": 100000005,
                    "uuid": "00000000-0000-0000-0000-000000000005",
                    "sport": 3,
                    "sport_detail": 3,
                    "sport_editable": false,
                    "title": "2023-01-01 晚上 骑行",
                    "duration": 4341,
                    "distance": 28016,
                    "elevation_gain": 164,
                    "start_time": 659507000,
                    "thumbnail": "https://cdn.example.com/workout/00000000-0000-0000-0000-000000000005.png!workoutThumb",
                    "tss": 0,
                    "loc_source": 1,
                    "has_cadence": true,
                    "has_heartrate": true,
                    "has_power": false,
                    "credits": 31692,
                    "avg_speed": 23.22,
                    "hidden": 0,
                    "map_hidden": 0,
                    "is_merge": false,
                    "product": 16,
                    "product_name": "Device X",
                    "manufacturer": "Vendor A",
                    "title_city_name": "",
                    "cities": [
                      {
                        "country": "国家 A",
                        "province": "省份 A",
                        "city": "城市 A"
                      }
                    ],
                    "is_segment": true,
                    "slopes_overview": {}
                  },
                  {
                    "id": 100000012,
                    "uuid": "00000000-0000-0000-0000-000000000012",
                    "sport": 3,
                    "sport_detail": 3,
                    "sport_editable": false,
                    "title": "2023-01-01 晚上 骑行",
                    "duration": 1379,
                    "distance": 10088,
                    "elevation_gain": 39,
                    "start_time": 882367000,
                    "thumbnail": "https://cdn.example.com/workout/00000000-0000-0000-0000-000000000012.png!workoutThumb",
                    "tss": 0,
                    "loc_source": 1,
                    "has_cadence": true,
                    "has_heartrate": false,
                    "has_power": false,
                    "credits": 11449,
                    "avg_speed": 26.316,
                    "hidden": 0,
                    "map_hidden": 0,
                    "is_merge": false,
                    "product": 16,
                    "product_name": "Device X",
                    "manufacturer": "Vendor A",
                    "title_city_name": "",
                    "cities": [
                      {
                        "country": "国家 A",
                        "province": "省份 A",
                        "city": "城市 A"
                      }
                    ],
                    "is_segment": false,
                    "slopes_overview": {}
                  },
                  {
                    "id": 100000016,
                    "uuid": "00000000-0000-0000-0000-000000000016",
                    "sport": 3,
                    "sport_detail": 3,
                    "sport_editable": false,
                    "title": "2023-01-01 晚上 骑行",
                    "duration": 1345,
                    "distance": 9887,
                    "elevation_gain": 41,
                    "start_time": 1031218000,
                    "thumbnail": "https://cdn.example.com/workout/00000000-0000-0000-0000-000000000016.png!workoutThumb",
                    "tss": 0,
                    "loc_source": 1,
                    "has_cadence": true,
                    "has_heartrate": false,
                    "has_power": false,
                    "credits": 11252,
                    "avg_speed": 26.46,
                    "hidden": 0,
                    "map_hidden": 0,
                    "is_merge": false,
                    "product": 16,
                    "product_name": "Device X",
                    "manufacturer": "Vendor A",
                    "title_city_name": "",
                    "cities": [
                      {
                        "country": "国家 A",
                        "province": "省份 A",
                        "city": "城市 A"
                      }
                    ],
                    "is_segment": false,
                    "slopes_overview": {}
                  }
                ]
              },
              "msg": ""
            }
            """)
            .BuildHttpClient();
        var xingZheHttpClient = new XingZheHttpClient(httpClient);

        var response = await xingZheHttpClient.GetActivitiesAsync(
            ActivitiesRequest.From(),
            TestContext.CancellationToken);

        Assert.HasCount(5, response.Data.Activities);
    }

    [TestMethod]
    public async Task GetActivityAsync()
    {
        using var httpClient = MockJsonResponseHttpMessageHandler.Create("""
            {
              "code": 200,
              "data": {
                "workout": {
                  "title": "2023-01-01 下午 骑行",
                  "id": 100000001,
                  "sport": 3,
                  "sport_detail": 3,
                  "sport_editable": false,
                  "map_hidden": false,
                  "points_hidden": false,
                  "like_count": 0,
                  "comment_count": 0,
                  "workout_id": 100000001,
                  "avg_speed": 25.848,
                  "max_speed": 43.74,
                  "hidden": 0,
                  "duration": 14191,
                  "is_valid": 1,
                  "is_merge": false,
                  "calories": 2500000,
                  "start_time": 0,
                  "end_time": 15521000,
                  "upload_time": "2023-01-01 17:18:15",
                  "distance": 101902,
                  "uuid": "00000000-0000-0000-0000-000000000000",
                  "thumbnail": "https://cdn.example.com/workout/00000000-0000-0000-0000-000000000000.png",
                  "point_counts": 14216,
                  "elevation_gain": 470,
                  "elevation_loss": 452,
                  "detail": "",
                  "credits": 124,
                  "credits_raw": 123591,
                  "cities": {
                    "cities": [
                      9901
                    ]
                  },
                  "segments_km": [],
                  "threed_workout": "",
                  "user": 1000001,
                  "loc_source": 14,
                  "other_info": {},
                  "grade_data": {
                    "down_distance": 4019,
                    "down_duration": 559,
                    "flat_distance": 94155,
                    "flat_duration": 13112,
                    "up_distance": 3726,
                    "up_duration": 559,
                    "vam": 132.292,
                    "max_altitude": 224,
                    "avg_altitude": 65036,
                    "min_altitude": 88
                  },
                  "equipment_info": [
                    {
                      "product": 16,
                      "software_version": 109,
                      "timeCreated": "2023-01-01T04:58:42Z",
                      "serialNumber": 100001,
                      "number": 2700,
                      "productName": "Device X",
                      "hardware_version": 12,
                      "manufacturer": "Vendor A",
                      "name": "Device X",
                      "name_cn": "设备 X",
                      "vendor": "Vendor A"
                    }
                  ],
                  "desc": "",
                  "source": "PhoneModel , 13 , 3.20.3",
                  "weather": {
                    "min_temp": 0,
                    "avg_temp": 29,
                    "max_temp": 21
                  },
                  "is_fit": true,
                  "merge_records": [],
                  "product": 16,
                  "product_name": "Device X",
                  "manufacturer": "Vendor A",
                  "segments_hr": "",
                  "segments_ca": "",
                  "min_grade": -9,
                  "max_grade": 9,
                  "avg_grade": 0,
                  "max_cadence": 136,
                  "avg_cadence": 92,
                  "max_heartrate": 176,
                  "avg_heartrate": 148,
                  "hr_max": 200,
                  "hr_threshold": 172,
                  "power_max": 0,
                  "power_avg": 0,
                  "power_np": 0,
                  "power_if": 0,
                  "power_vi": 0,
                  "power_tss": 0,
                  "power_ftp": 200,
                  "left_balance": 0,
                  "right_balance": 0,
                  "left_right_balance": 0,
                  "avg_left_pedal_smoothness": 0,
                  "avg_right_pedal_smoothness": 0,
                  "avg_left_torque_effectiveness": 0,
                  "avg_right_torque_effectiveness": 0,
                  "heart_source": 2,
                  "cadence_source": 2,
                  "power_source": 0,
                  "segments_power": 0,
                  "max_altitude": 224,
                  "avg_altitude": 65036,
                  "min_altitude": 88,
                  "is_like": 0,
                  "is_ai_ready": false,
                  "ai_short_analysis": "",
                  "validation": {},
                  "is_tag_cvp": false,
                  "workout_rating": "S+",
                  "name": "Device X",
                  "name_cn": "设备 X",
                  "vendor": "Vendor A"
                },
                "user": {
                  "userid": 1000001,
                  "username": "User_A",
                  "avatar": "https://cdn.example.com/user/1000001/avatar.jpg",
                  "medal_small": [
                    {
                      "url": "http://cdn.example.com/medal/00000000000000000000000000000000.png",
                      "mlevel": 0,
                      "mid": 78
                    }
                  ],
                  "ulevel": 9,
                  "main_team": "Club_A:100001",
                  "license_number": "",
                  "skin": "",
                  "skin_color": "",
                  "pro_name": "Player A",
                  "pro_stime": 0,
                  "pro_etime": 10540800000,
                  "is_pro": false,
                  "ftp": 190,
                  "lthr": 184,
                  "max_hr": 201,
                  "weight": 57,
                  "segment_cadence": "0;60;80;95;160",
                  "segment_heart": "0;100;120;140;160;180;201",
                  "segment_power": ""
                },
                "slopes": [],
                "segments": [
                  {
                    "id": 24040416,
                    "title": "示例赛段 A",
                    "workout_id": 100000001,
                    "lushu_id": 3731045,
                    "duration": "00:11:19",
                    "start": 1601,
                    "end": 2274,
                    "rank": 63,
                    "is_pb": false
                  }
                ],
                "pois": [],
                "laps": []
              },
              "msg": ""
            }
            """)
            .BuildHttpClient();
        var xingZheHttpClient = new XingZheHttpClient(httpClient);

        var result = await xingZheHttpClient.GetActivityAsync(
            default,
            TestContext.CancellationToken);

        Assert.AreEqual(100000001, result.Data.Workout.Id);
    }

    [TestMethod]
    public async Task GetActivitySamplesAsync()
    {
        using var httpClient = MockJsonResponseHttpMessageHandler.Create("""
            {
              "code": 200,
              "data": {
                "altitude": [120, 120, 120],
                "cadence": [78, 90, 120],
                "distance": [0.0, 10, 50.2],
                "heartrate": [163, 190, 201],
                "left_balance": [],
                "left_pedal_smoothness": [],
                "left_torque_effectiveness": [],
                "location": [ [1.0, 1.0], [2.0, 2.0], [3.0, 3.0] ],
                "power": [],
                "right_balance": [],
                "right_pedal_smoothness": [],
                "right_torque_effectiveness": [],
                "speed": [3.91, 10.5, 30.6 ],
                "temperature": [ 15, 16, 15 ],
                "timestamp": [ 1697950723, 1697950724, 1697950725 ]
              },
              "msg": ""
            }
            """)
            .BuildHttpClient();
        var xingZheHttpClient = new XingZheHttpClient(httpClient);

        var response = await xingZheHttpClient.GetActivitySamplesAsync(
            0,
            TestContext.CancellationToken);

        Assert.HasCount(3, response.Data.Timestamp);
    }



    public TestContext TestContext { get; set; }
}



file sealed class MockJsonResponseHttpMessageHandler(
        string responseJson,
        HttpStatusCode statusCode = HttpStatusCode.OK
    ) : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var response = new HttpResponseMessage(statusCode)
        {
            Content = new StringContent(responseJson, Encoding.UTF8, "application/json")
        };
        return Task.FromResult(response);
    }

    public HttpClient BuildHttpClient() => new(this) { BaseAddress = new("https://example.test/") };


    public static MockJsonResponseHttpMessageHandler Create(string json, HttpStatusCode statusCode = HttpStatusCode.OK)
    {
        return new MockJsonResponseHttpMessageHandler(json, statusCode);
    }
}