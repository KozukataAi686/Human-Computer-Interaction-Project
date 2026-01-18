using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Controls; // 关键：必须引用这个，因为 GoalItem 里有 CheckBox

namespace InnerSpace
{
    // ↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓
    // 关键点：GoalItem 必须定义在这里！
    // 确保你的文件里有这一段代码！
    // ↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓
    public class GoalItem
    {
        public string Text { get; set; } = string.Empty;
        public int Weight { get; set; }
        public string Type { get; set; } = string.Empty;
        public bool IsCompleted { get; set; }
        public CheckBox CheckBoxRef { get; set; } = null!;
    }
    // ↑↑↑↑↑↑↑↑↑↑↑↑↑↑↑↑↑↑↑↑↑↑↑↑↑↑↑↑↑↑↑↑↑↑↑↑↑

    // 每日记录的数据结构
    public class DailyRecord
    {
        public DateTime Date { get; set; }
        public int TotalScore { get; set; }
        public List<MoodPoint> MoodHistory { get; set; } = new List<MoodPoint>();

        // 这里用到了上面的 GoalItem
        public List<GoalItem> Tasks { get; set; } = new List<GoalItem>();
    }

    // 情绪点结构
    public class MoodPoint
    {
        public DateTime Time { get; set; }
        public double Value { get; set; }
        public string Comment { get; set; }
    }

    // 全局数据管理器
    public static class GlobalData
    {
        public static List<DailyRecord> History { get; set; } = new List<DailyRecord>();
        public static List<GoalItem> TodayTasks { get; set; } = new List<GoalItem>();

        static GlobalData()
        {
            // === 生成演示用的假数据 ===
            var r = new Random();
            for (int i = 5; i >= 1; i--)
            {
                var date = DateTime.Today.AddDays(-i);
                var record = new DailyRecord
                {
                    Date = date,
                    TotalScore = r.Next(40, 100),
                    Tasks = new List<GoalItem>
                    {
                        new GoalItem { Text = "复习人机交互", IsCompleted = true, Weight = 5 },
                        new GoalItem { Text = "健身环大冒险", IsCompleted = r.Next(0, 2) == 1, Weight = 3 },
                        new GoalItem { Text = "整理桌面", IsCompleted = true, Weight = 2 }
                    }
                };

                for (int h = 9; h <= 23; h += 3)
                {
                    record.MoodHistory.Add(new MoodPoint
                    {
                        Time = date.AddHours(h),
                        Value = r.Next(30, 95),
                        Comment = "模拟记录"
                    });
                }
                History.Add(record);
            }

            if (!History.Any(x => x.Date.Date == DateTime.Today))
            {
                History.Add(new DailyRecord { Date = DateTime.Today });
            }
        }

        public static DailyRecord GetRecord(DateTime date)
        {
            var record = History.FirstOrDefault(x => x.Date.Date == date.Date);
            if (record == null)
            {
                record = new DailyRecord { Date = date };
                History.Add(record);
            }
            return record;
        }

        public static void AddMood(double value, string comment)
        {
            var record = GetRecord(DateTime.Today);
            record.MoodHistory.Add(new MoodPoint
            {
                Time = DateTime.Now,
                Value = value,
                Comment = comment
            });
        }

        public static void UpdateTodayScore(int score, List<GoalItem> currentTasks)
        {
            var record = GetRecord(DateTime.Today);
            record.TotalScore = score;
            record.Tasks = new List<GoalItem>(currentTasks);
        }
    }
}