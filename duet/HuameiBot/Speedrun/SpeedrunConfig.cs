using System;
using System.Collections.Generic;
using System.Linq;
using Uw4.Bot.Harness;
using Uw4.Bot.Nav;
using Uw4.Bot.Player;
using Uw4.Bot.Video;
using Uw4.Core.Flow;
using Uw4.Core.Prompts;
using Uw4.Core.Rules;
using Uw4.Data;

namespace Uw4.Bot.Speedrun;

public sealed record SpeedrunConfig(
    int Hero = 5,
    int Seed = 1,
    string Gate = "1a",
    string OpeningMode = "B", // "B" = 特訂複製 2 艘 #25；"A" = 先改艙速出航對照
    bool StripArmorOnCopy = true, // true: 23d / 43.8k 乾淨樣板；false: 27d / 49.4k 保留裝甲尾砲
    bool FlipSquareSailsOnAuto = true,
    long DepartIndiaGold = 240000,
    long MaxIndiaDay = 175,
    bool FromTitle = false,
    string RecordVideoPath = "",
    long MaxDays = 600,
    int MaxSteps = 120000,
    double Minutes = 5.0,
    string ResumePath = "", // dev benchmark: continue from a UW4SR_DUMP_PHASES snapshot
    int UntilPhase = -1); // dev benchmark: stop once the run enters a phase above this one

public sealed record Gate1AResult(
    int Seed,
    string Gate,
    string OpeningMode,
    bool FromTitle,
    bool Gate1AOk,
    long Days,
    int Steps,
    long Ships5Day,
    long AutoSailDay,
    long E243Day,
    long Item184Day,
    long MalaccaDay,
    long Gold,
    int Ships,
    int CargoCap,
    bool EvanActive,
    int Docks,
    bool GameOver,
    bool ReturnedTitle,
    string Stop,
    string FailCode,
    double Sec,
    string VideoPath,
    long CharlieDay = -1,
    long Proof196Day = -1,
    long Saeki188Day = -1,
    long HangzhouMil7kDay = -1,
    int RapidGunShips = 0,
    long Proof197Day = -1,
    bool Gate1BOk = false,
    long India184Day = -1,
    long E224Day = -1,
    long Proof194Day = -1,
    long Sher37Day = -1,
    long Proof193Day = -1,
    bool Gate2Ok = false,
    long Proof192Day = -1,
    bool Gate3Ok = false,
    long Proof198Day = -1,
    long Proof195Day = -1,
    bool Ending = false,
    bool Gate4Ok = false,
    long[]? PhaseDays = null,
    NavalBattleStats? Naval = null,
    SortedDictionary<int, NavalBattleStats>? NavalByPhase = null);
