using ThabeSoft.Strack.IGPSport;
using ThabeSoft.Strack.IGPSport.Models;

namespace ThabeSoft.Strack.UnitTests.Http;


[TestClass]
public class IGPSportClientTests
{
    [TestMethod]
    public async Task GetUserAsync()
    {
        using var httpClient = ResponseContent.User.Json
            .MockJsonResponseHttpClient();
        var client = new IGPSportClient(httpClient);

        var response = await client.GetUserAsync(TestContext.CancellationToken);

        Assert.AreEqual(ResponseContent.User.MemberId, response.Data.Id.Value);
    }

    [TestMethod]
    public async Task GetActivitiesAsync()
    {
        using var httpClient = ResponseContent.Activities.Json
            .MockJsonResponseHttpClient();
        var client = new IGPSportClient(httpClient);

        var response = await client.GetActivitiesAsync(
            ActivitiesQuery.Create(),
            TestContext.CancellationToken);

        Assert.HasCount(3, response.Data.Items);
    }

    [TestMethod]
    public async Task GetActivityLapAsync()
    {
        using var httpClient = ResponseContent.ActivityLap.Json
            .MockJsonResponseHttpClient();
        var client = new IGPSportClient(httpClient);

        var response = await client.GetActivityLapAsync(
            IGPSportActivityId.From(0),
            TestContext.CancellationToken);

        Assert.HasCount(ResponseContent.ActivityLap.Count, response.Data.Items);
    }

    public TestContext TestContext { get; set; }
}

// 响应结果
file static class ResponseContent
{
    public static class User
    {
        public const long MemberId = 123456;

        public static string Json { get; } = $$"""
            {
              "code": 0,
              "message": "",
              "data": {
                "strMemberId": "AbCdEfGhIjKlMnOpQrStUvWxYz==",
                "memberId": {{MemberId}},
                "nickName": "FakeRider_01",
                "avatar": "https://example.com/avatar/fake-rider-01.png",
                "sex": 1,
                "cityId": 999,
                "cityName": "测试市",
                "provinceName": "测试省",
                "height": 175,
                "weight": 68,
                "birthDate": "1998-06-15",
                "mhr": 195,
                "lthr": 172,
                "rideTime": 1200000,
                "rideDistance": 8500000,
                "rideCalorie": 320000,
                "rideNum": 150,
                "timeZone": 28800,
                "bikeWeight": 9,
                "bikeWheelSize": 2100,
                "regTime": "03/15/2024 10:20:30",
                "integral": 120,
                "vO2max": 48,
                "ftp": 210,
                "attention": 15,
                "fans": 22,
                "unitMetric": 0,
                "unitTemperature": 0,
                "unitWeight": 0,
                "unitHeight": 0,
                "unitLength": 0,
                "viewFriends": 1,
                "deviceName": "FakeDevice_A,FakeDevice_B,FakeDevice_C",
                "hasPassword": true,
                "phone": "13900001234",
                "isOfficial": false,
                "momentCount": 88,
                "isIdentified": false,
                "type": 1,
                "shareUrl": ""
              }
            }
            """;
    }

    public static class Activities
    {
        public const string Json = """
        {
            "code": 0,
            "data": [
            {
                "items": [
                {
                    "avgAlt": 118,
                    "avgHr": 124,
                    "avgNegGrade": -0.9,
                    "avgNegVerticalSpeed": -98.4,
                    "avgPace": 272,
                    "avgPosGrade": 0.85,
                    "avgPosVerticalSpeed": 92.1,
                    "avgSpeed": 3.68,
                    "avgTemperature": 15,
                    "differ": 0,
                    "distance": 1350,
                    "lap": "1",
                    "maxAlt": 126.5,
                    "maxHr": 152,
                    "maxNegGrade": -3.1,
                    "maxPosGrade": 2.2,
                    "maxSpeed": 5.9,
                    "maxTemperature": 17,
                    "times": 320,
                    "totalAscent": 4,
                    "totalCalories": 58,
                    "totalDescent": 5,
                    "totalTimerTime": 320,
                    "wktStepName": ""
                },
                {
                    "avgAlt": 122,
                    "avgHr": 131,
                    "avgNegGrade": -1.2,
                    "avgNegVerticalSpeed": -112.6,
                    "avgPace": 258,
                    "avgPosGrade": 1.1,
                    "avgPosVerticalSpeed": 104.8,
                    "avgSpeed": 3.88,
                    "avgTemperature": 16,
                    "differ": 0,
                    "distance": 1425,
                    "lap": "2",
                    "maxAlt": 134.2,
                    "maxHr": 160,
                    "maxNegGrade": -4.0,
                    "maxPosGrade": 2.6,
                    "maxSpeed": 6.2,
                    "maxTemperature": 18,
                    "times": 340,
                    "totalAscent": 5,
                    "totalCalories": 62,
                    "totalDescent": 6,
                    "totalTimerTime": 340,
                    "wktStepName": ""
                },
                {
                    "avgAlt": 126,
                    "avgHr": 136,
                    "avgNegGrade": -1.4,
                    "avgNegVerticalSpeed": -128.3,
                    "avgPace": 246,
                    "avgPosGrade": 1.25,
                    "avgPosVerticalSpeed": 118.7,
                    "avgSpeed": 4.06,
                    "avgTemperature": 17,
                    "differ": 0,
                    "distance": 1425,
                    "lap": "3",
                    "maxAlt": 138.8,
                    "maxHr": 164,
                    "maxNegGrade": -4.6,
                    "maxPosGrade": 3.0,
                    "maxSpeed": 6.5,
                    "maxTemperature": 19,
                    "times": 340,
                    "totalAscent": 6,
                    "totalCalories": 65,
                    "totalDescent": 7,
                    "totalTimerTime": 340,
                    "wktStepName": ""
                }
                ],
                "lapName": "计圈",
                "lapType": "normal"
            },
            {
                "items": [
                {
                    "avgAlt": 122,
                    "avgHr": 130,
                    "avgNegGrade": -1.2,
                    "avgNegVerticalSpeed": -113.1,
                    "avgPosGrade": 1.05,
                    "avgPosVerticalSpeed": 105.2,
                    "avgPower": 0,
                    "avgSpeed": 3.87,
                    "avgTemperature": 16,
                    "differ": 0,
                    "distance": 4200,
                    "lap": "全段",
                    "leftBalance": -65535,
                    "maxAlt": 138.8,
                    "maxHr": 164,
                    "maxNegGrade": -4.6,
                    "maxPosGrade": 3.0,
                    "maxPower": 0,
                    "maxSpeed": 6.5,
                    "maxTemperature": 19,
                    "normalizedPower": 0,
                    "rightBalance": -65535,
                    "times": 1000,
                    "totalAscent": 15,
                    "totalCalories": 185,
                    "totalDescent": 18,
                    "totalTimerTime": 1000
                }
                ],
                "lapName": "全段",
                "lapType": "all"
            }
            ],
            "message": "success",
            "success": true
        }
        """;
    }
    public static class Activity
    {
        public const long RideId = 90000001;
        public const long MemberId = 2000001;

        public static string Json = $$"""
            {
              "code": 0,
              "message": "success",
              "data": {
                "rideId": {{RideId}},
                "memberId": {{MemberId}},
                "title": "户外骑行",
                "product": 301,
                "softwareVersion": "1.50",
                "avgSpeed": 4.05,
                "avgMovingSpeed": 4.05,
                "maxSpeed": 6.4,
                "startTimeWithWeek": "2025.08.12 星期二 09:30",
                "startTime": "2025-08-12 09:30:15",
                "movingTime": 900,
                "endTime": "2025-08-12 10:48:30",
                "totalMovingTime": 900,
                "totalTime": 3600,
                "rideDistance": 3645,
                "totalAscent": 10,
                "minHrm": 100,
                "avgHrm": 130,
                "maxHrm": 162,
                "avgPower": 0,
                "maxPower": 0,
                "avgAltitude": 120,
                "minAltitude": 115,
                "maxAltitude": 126,
                "calorie": 170,
                "upslopeMaxGrade": 3.2,
                "downslopeMaxGrade": -4.8,
                "upslopeAvgVerticalSpeed": 110,
                "upslopeMaxVerticalSpeed": 480,
                "downslopeAvgVerticalSpeed": -130,
                "downslopeMaxVerticalSpeed": -1100,
                "avgTemperature": 16,
                "maxTemperature": 18,
                "upslopeDistance": 650,
                "upslopeAvgGrade": 1.1,
                "downslopeDistance": 850,
                "totalDescent": 14,
                "downslopeAvgGrade": -1.2,
                "exerciseType": 0,
                "manufacturer": 115,
                "avgBalance": [
                  -65535,
                  -65535
                ],
                "avgTQEffect": [
                  null,
                  null
                ],
                "avgPedSmooth": [
                  null,
                  null
                ],
                "avgPco": [
                  null,
                  null
                ],
                "spZoom": [
                  {
                    "grade": 1,
                    "zoom": "0-18",
                    "startNum": 0,
                    "endNum": 18,
                    "percentage": 60,
                    "time": 540
                  },
                  {
                    "grade": 2,
                    "zoom": "18-25",
                    "startNum": 18,
                    "endNum": 25,
                    "percentage": 40,
                    "time": 360
                  },
                  {
                    "grade": 3,
                    "zoom": "25-30",
                    "startNum": 25,
                    "endNum": 30,
                    "percentage": 0,
                    "time": 0
                  },
                  {
                    "grade": 4,
                    "zoom": "30-35",
                    "startNum": 30,
                    "endNum": 35,
                    "percentage": 0,
                    "time": 0
                  },
                  {
                    "grade": 5,
                    "zoom": "35-999",
                    "startNum": 35,
                    "endNum": 999,
                    "percentage": 0,
                    "time": 0
                  }
                ],
                "hrZoom": [
                  {
                    "grade": 1,
                    "zoom": "0-119",
                    "startNum": 0,
                    "endNum": 119,
                    "percentage": 12.5,
                    "time": 112
                  },
                  {
                    "grade": 2,
                    "zoom": "119-144",
                    "startNum": 119,
                    "endNum": 144,
                    "percentage": 62.5,
                    "time": 562
                  },
                  {
                    "grade": 3,
                    "zoom": "144-167",
                    "startNum": 144,
                    "endNum": 167,
                    "percentage": 25,
                    "time": 226
                  },
                  {
                    "grade": 4,
                    "zoom": "167-178",
                    "startNum": 167,
                    "endNum": 178,
                    "percentage": 0,
                    "time": 0
                  },
                  {
                    "grade": 5,
                    "zoom": "178-203",
                    "startNum": 178,
                    "endNum": 203,
                    "percentage": 0,
                    "time": 0
                  }
                ],
                "upAndDownSlopeZoom": [
                  {
                    "type": 0,
                    "distance": 850.5,
                    "percentage": 0.24
                  },
                  {
                    "type": 2,
                    "distance": 650.2,
                    "percentage": 0.18
                  },
                  {
                    "type": 1,
                    "distance": 2144.3,
                    "percentage": 0.58
                  }
                ],
                "fitUrl": "https://example.com/fit/fake-ride-90000001.fit",
                "status": 1,
                "errorType": 0,
                "openStatus": 0,
                "dataSyncStravaStatus": 1,
                "deviceInfo": {
                  "deviceName": "FakeDevice_01",
                  "deviceImage": "https://example.com/device/fake-device-01.png",
                  "softwareVersion": "1.50"
                },
                "fitFixed": false,
                "hideStartAndEnd": true,
                "hideStartAndEndDistance": 1000,
                "label": 1,
                "recordTime": 900,
                "deviceIcon": "https://example.com/device/fake-device-icon.png",
                "icon": "https://example.com/icon/fake-activity-icon.png"
              }
            }
            """;
    }
    public static class ActivityLap
    {
        public const int Count = 2;
        public const string Json = """
        {
          "code": 0,
          "data": [
            {
              "items": [
                {
                  "avgAlt": 118,
                  "avgHr": 124,
                  "avgNegGrade": -0.9,
                  "avgNegVerticalSpeed": -98.4,
                  "avgPace": 272,
                  "avgPosGrade": 0.85,
                  "avgPosVerticalSpeed": 92.1,
                  "avgSpeed": 3.68,
                  "avgTemperature": 15,
                  "differ": 0,
                  "distance": 1350,
                  "lap": "1",
                  "maxAlt": 126.5,
                  "maxHr": 152,
                  "maxNegGrade": -3.1,
                  "maxPosGrade": 2.2,
                  "maxSpeed": 5.9,
                  "maxTemperature": 17,
                  "times": 320,
                  "totalAscent": 4,
                  "totalCalories": 58,
                  "totalDescent": 5,
                  "totalTimerTime": 320,
                  "wktStepName": ""
                },
                {
                  "avgAlt": 122,
                  "avgHr": 131,
                  "avgNegGrade": -1.2,
                  "avgNegVerticalSpeed": -112.6,
                  "avgPace": 258,
                  "avgPosGrade": 1.1,
                  "avgPosVerticalSpeed": 104.8,
                  "avgSpeed": 3.88,
                  "avgTemperature": 16,
                  "differ": 0,
                  "distance": 1425,
                  "lap": "2",
                  "maxAlt": 134.2,
                  "maxHr": 160,
                  "maxNegGrade": -4.0,
                  "maxPosGrade": 2.6,
                  "maxSpeed": 6.2,
                  "maxTemperature": 18,
                  "times": 340,
                  "totalAscent": 5,
                  "totalCalories": 62,
                  "totalDescent": 6,
                  "totalTimerTime": 340,
                  "wktStepName": ""
                },
                {
                  "avgAlt": 126,
                  "avgHr": 136,
                  "avgNegGrade": -1.4,
                  "avgNegVerticalSpeed": -128.3,
                  "avgPace": 246,
                  "avgPosGrade": 1.25,
                  "avgPosVerticalSpeed": 118.7,
                  "avgSpeed": 4.06,
                  "avgTemperature": 17,
                  "differ": 0,
                  "distance": 1425,
                  "lap": "3",
                  "maxAlt": 138.8,
                  "maxHr": 164,
                  "maxNegGrade": -4.6,
                  "maxPosGrade": 3.0,
                  "maxSpeed": 6.5,
                  "maxTemperature": 19,
                  "times": 340,
                  "totalAscent": 6,
                  "totalCalories": 65,
                  "totalDescent": 7,
                  "totalTimerTime": 340,
                  "wktStepName": ""
                }
              ],
              "lapName": "计圈",
              "lapType": "normal"
            },
            {
              "items": [
                {
                  "avgAlt": 122,
                  "avgHr": 130,
                  "avgNegGrade": -1.2,
                  "avgNegVerticalSpeed": -113.1,
                  "avgPosGrade": 1.05,
                  "avgPosVerticalSpeed": 105.2,
                  "avgPower": 0,
                  "avgSpeed": 3.87,
                  "avgTemperature": 16,
                  "differ": 0,
                  "distance": 4200,
                  "lap": "全段",
                  "leftBalance": -65535,
                  "maxAlt": 138.8,
                  "maxHr": 164,
                  "maxNegGrade": -4.6,
                  "maxPosGrade": 3.0,
                  "maxPower": 0,
                  "maxSpeed": 6.5,
                  "maxTemperature": 19,
                  "normalizedPower": 0,
                  "rightBalance": -65535,
                  "times": 1000,
                  "totalAscent": 15,
                  "totalCalories": 185,
                  "totalDescent": 18,
                  "totalTimerTime": 1000
                }
              ],
              "lapName": "全段",
              "lapType": "all"
            }
          ],
          "message": "success",
          "success": true
        }
        """;
    }
}