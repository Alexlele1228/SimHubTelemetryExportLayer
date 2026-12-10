using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using GameReaderCommon;
using GameReaderCommon.Feedback;
using GameReaderCommon.GameSettings.Car;

namespace SimHubTelemetryExportLayer
{
    /// <summary>
    /// Normalized values from one DataUpdate callback. Coordinates are copied.
    /// Use SimHub-owned objects and collections synchronously in the callback.
    /// </summary>
    public sealed class TelemetryFrame
    {
        internal TelemetryFrame(StatusDataBase data)
        {
            ABSActive = data.ABSActive;
            ABSLevel = data.ABSLevel;
            AccelerationHeave = data.AccelerationHeave;
            AccelerationSurge = data.AccelerationSurge;
            AccelerationSway = data.AccelerationSway;
            AirTemperature = data.AirTemperature;
            AllTimeBest = data.AllTimeBest;
            BeaconActive = data.BeaconActive;
            BestLapOpponent = data.BestLapOpponent;
            BestLapOpponentPosition = data.BestLapOpponentPosition;
            BestLapOpponentSameClassPosition = data.BestLapOpponentSameClassPosition;
            BestLapSameClassOpponent = data.BestLapSameClassOpponent;
            BestLapTime = data.BestLapTime;
            BestSessionSplits = data.BestSessionSplits;
            BestSessionSplitsPlayerClass = data.BestSessionSplitsPlayerClass;
            BestSplitDelta = data.BestSplitDelta;
            Brake = data.Brake;
            BrakeBias = data.BrakeBias;
            BrakeLightsActive = data.BrakeLightsActive;
            BrakesTemperatureAvg = data.BrakesTemperatureAvg;
            BrakesTemperatureMax = data.BrakesTemperatureMax;
            BrakesTemperatureMin = data.BrakesTemperatureMin;
            BrakeTemperatureFrontLeft = data.BrakeTemperatureFrontLeft;
            BrakeTemperatureFrontRight = data.BrakeTemperatureFrontRight;
            BrakeTemperatureRearLeft = data.BrakeTemperatureRearLeft;
            BrakeTemperatureRearRight = data.BrakeTemperatureRearRight;
            CarClass = data.CarClass;
            CarCoordinates = (double[])data.CarCoordinates?.Clone();
            CarDamage1 = data.CarDamage1;
            CarDamage2 = data.CarDamage2;
            CarDamage3 = data.CarDamage3;
            CarDamage4 = data.CarDamage4;
            CarDamage5 = data.CarDamage5;
            CarDamagesAvg = data.CarDamagesAvg;
            CarDamagesMax = data.CarDamagesMax;
            CarDamagesMin = data.CarDamagesMin;
            CarId = data.CarId;
            CarModel = data.CarModel;
            CarSettings = data.CarSettings;
            CarSettings_CurrentDisplayedRPMPercent = data.CarSettings_CurrentDisplayedRPMPercent;
            CarSettings_CurrentGearRedLineRPM = data.CarSettings_CurrentGearRedLineRPM;
            CarSettings_FuelAlertActive = data.CarSettings_FuelAlertActive;
            CarSettings_FuelAlertEnabled = data.CarSettings_FuelAlertEnabled;
            CarSettings_FuelAlertFuelRemainingLaps = data.CarSettings_FuelAlertFuelRemainingLaps;
            CarSettings_FuelAlertLaps = data.CarSettings_FuelAlertLaps;
            CarSettings_MaxFUEL = data.CarSettings_MaxFUEL;
            CarSettings_MaxGears = data.CarSettings_MaxGears;
            CarSettings_MaxRPM = data.CarSettings_MaxRPM;
            CarSettings_MinimumShownRPM = data.CarSettings_MinimumShownRPM;
            CarSettings_RedLineDisplayedPercent = data.CarSettings_RedLineDisplayedPercent;
            CarSettings_RedLineRPM = data.CarSettings_RedLineRPM;
            CarSettings_RPMRedLinePerGearOverride = data.CarSettings_RPMRedLinePerGearOverride;
            CarSettings_RPMRedLineReached = data.CarSettings_RPMRedLineReached;
            CarSettings_RPMRedLineSetting = data.CarSettings_RPMRedLineSetting;
            CarSettings_RPMShiftLight1 = data.CarSettings_RPMShiftLight1;
            CarSettings_RPMShiftLight2 = data.CarSettings_RPMShiftLight2;
            Clutch = data.Clutch;
            CompletedLaps = data.CompletedLaps;
            CruiseControlActive = data.CruiseControlActive;
            CruiseControlSpeedKmh = data.CruiseControlSpeedKmh;
            CruiseControlSpeedLocal = data.CruiseControlSpeedLocal;
            CruiseControlSpeedMph = data.CruiseControlSpeedMph;
            CurrentLap = data.CurrentLap;
            CurrentLapTime = data.CurrentLapTime;
            CurrentSectorIndex = data.CurrentSectorIndex;
            DeltaToAllTimeBest = data.DeltaToAllTimeBest;
            DeltaToSessionBest = data.DeltaToSessionBest;
            DifferentialEntryPercent = data.DifferentialEntryPercent;
            DifferentialExitPercent = data.DifferentialExitPercent;
            DifferentialMiddlePercent = data.DifferentialMiddlePercent;
            DifferentialOffThrottlePercent = data.DifferentialOffThrottlePercent;
            DifferentialOnThrottlePercent = data.DifferentialOnThrottlePercent;
            DraftEstimate = data.DraftEstimate;
            DRSAvailable = data.DRSAvailable;
            DRSEnabled = data.DRSEnabled;
            DRSOpenPercent = data.DRSOpenPercent;
            EngineBrakeLevel = data.EngineBrakeLevel;
            EngineIgnitionOn = data.EngineIgnitionOn;
            EngineMap = data.EngineMap;
            EngineStarted = data.EngineStarted;
            EngineTorque = data.EngineTorque;
            ERSBatteryMax = data.ERSBatteryMax;
            ERSBatteryPercent = data.ERSBatteryPercent;
            ERSBatteryStored = data.ERSBatteryStored;
            ERSDeployMode = data.ERSDeployMode;
            ERSDeployModeHigh = data.ERSDeployModeHigh;
            ERSDeployModeLow = data.ERSDeployModeLow;
            ERSDeployModeMedium = data.ERSDeployModeMedium;
            ERSDeployModeNone = data.ERSDeployModeNone;
            ERSDeployModeOvertake = data.ERSDeployModeOvertake;
            ERSDeployModeQualifying = data.ERSDeployModeQualifying;
            ERSMax = data.ERSMax;
            ERSOvertakeActive = data.ERSOvertakeActive;
            ERSPercent = data.ERSPercent;
            ERSStored = data.ERSStored;
            EstimatedFuelRemaingLaps = data.EstimatedFuelRemaingLaps;
            FeedbackData = data.FeedbackData;
            FilteredRpms = data.FilteredRpms;
            FilteredSpeedKmh = data.FilteredSpeedKmh;
            FilteredSpeedLocal = data.FilteredSpeedLocal;
            FilteredSpeedMph = data.FilteredSpeedMph;
            Flag_Black = data.Flag_Black;
            Flag_Blue = data.Flag_Blue;
            Flag_Checkered = data.Flag_Checkered;
            Flag_Debris = data.Flag_Debris;
            Flag_Disqualified = data.Flag_Disqualified;
            Flag_FullCourseCaution = data.Flag_FullCourseCaution;
            Flag_FurledBlack = data.Flag_FurledBlack;
            Flag_Green = data.Flag_Green;
            Flag_Name = data.Flag_Name;
            Flag_OneLapToGreen = data.Flag_OneLapToGreen;
            Flag_Orange = data.Flag_Orange;
            Flag_Red = data.Flag_Red;
            Flag_White = data.Flag_White;
            Flag_Yellow = data.Flag_Yellow;
            FrontAntiRollBarLevel = data.FrontAntiRollBarLevel;
            FrontTyreCompound = data.FrontTyreCompound;
            Fuel = data.Fuel;
            FuelMixtureLevel = data.FuelMixtureLevel;
            FuelPercent = data.FuelPercent;
            FuelRaw = data.FuelRaw;
            FuelUnit = data.FuelUnit;
            Gear = data.Gear;
            GlobalAccelerationG = data.GlobalAccelerationG;
            GroundSpeedKmH = data.GroundSpeedKmH;
            GroundSpeedLocal = data.GroundSpeedLocal;
            GuessedElaspedGameTime = data.GuessedElaspedGameTime;
            Handbrake = data.Handbrake;
            HasMultipleClassOpponents = data.HasMultipleClassOpponents;
            HazardLightsActive = data.HazardLightsActive;
            HeadlightFlashActive = data.HeadlightFlashActive;
            HeadlightsActive = data.HeadlightsActive;
            HighBeamActive = data.HighBeamActive;
            HornActive = data.HornActive;
            InstantConsumption_L100KM = data.InstantConsumption_L100KM;
            InstantConsumption_MPG_UK = data.InstantConsumption_MPG_UK;
            InstantConsumption_MPG_US = data.InstantConsumption_MPG_US;
            IsGameReplay = data.IsGameReplay;
            IsInPit = data.IsInPit;
            IsInPitLane = data.IsInPitLane;
            IsInPitSince = data.IsInPitSince;
            IsLapValid = data.IsLapValid;
            IsSessionRestart = data.IsSessionRestart;
            LapInvalidated = data.LapInvalidated;
            LastCompletedSectorTime = data.LastCompletedSectorTime;
            LastCompletedSectorTimeAnyLap = data.LastCompletedSectorTimeAnyLap;
            LastLapTime = data.LastLapTime;
            LastLapTyreWearFrontLeft = data.LastLapTyreWearFrontLeft;
            LastLapTyreWearFrontRight = data.LastLapTyreWearFrontRight;
            LastLapTyreWearRearLeft = data.LastLapTyreWearRearLeft;
            LastLapTyreWearRearRight = data.LastLapTyreWearRearRight;
            LastPitStopDuration = data.LastPitStopDuration;
            LastSectorTime = data.LastSectorTime;
            LastSectorTimeAnyLap = data.LastSectorTimeAnyLap;
            LowBeamActive = data.LowBeamActive;
            MapAllowed = data.MapAllowed;
            MaxEngineTorque = data.MaxEngineTorque;
            MaxFuel = data.MaxFuel;
            MaxRpm = data.MaxRpm;
            MaxSpeedKmh = data.MaxSpeedKmh;
            MaxSpeedLocal = data.MaxSpeedLocal;
            MaxSpeedMph = data.MaxSpeedMph;
            MaxTurbo = data.MaxTurbo;
            MaxTurboBar = data.MaxTurboBar;
            OilPressure = data.OilPressure;
            OilPressureUnit = data.OilPressureUnit;
            OilTemperature = data.OilTemperature;
            Opponents = data.Opponents;
            OpponentsAheadOnTrack = data.OpponentsAheadOnTrack;
            OpponentsAheadOnTrackPlayerClass = data.OpponentsAheadOnTrackPlayerClass;
            OpponentsBehindOnTrack = data.OpponentsBehindOnTrack;
            OpponentsBehindOnTrackPlayerClass = data.OpponentsBehindOnTrackPlayerClass;
            OpponentsClassses = data.OpponentsClassses;
            OpponentsCount = data.OpponentsCount;
            OpponentsPlayerClass = data.OpponentsPlayerClass;
            OrientationPitch = data.OrientationPitch;
            OrientationPitchAcceleration = data.OrientationPitchAcceleration;
            OrientationPitchSanitized = data.OrientationPitchSanitized;
            OrientationRoll = data.OrientationRoll;
            OrientationRollAcceleration = data.OrientationRollAcceleration;
            OrientationRollSanitized = data.OrientationRollSanitized;
            OrientationYaw = data.OrientationYaw;
            OrientationYawAcceleration = data.OrientationYawAcceleration;
            OrientationYawSanitized = data.OrientationYawSanitized;
            OrientationYawVelocity = data.OrientationYawVelocity;
            OrientationYawWorld = data.OrientationYawWorld;
            PacketTime = data.PacketTime;
            ParkingBrakeActive = data.ParkingBrakeActive;
            PitchChangeVelocity = data.PitchChangeVelocity;
            PitchChangeVelocitySanitized = data.PitchChangeVelocitySanitized;
            PitLimiterOn = data.PitLimiterOn;
            PitLimiterSpeed = data.PitLimiterSpeed;
            PitLimiterSpeedMs = data.PitLimiterSpeedMs;
            PitSpeedLimitKmh = data.PitSpeedLimitKmh;
            PitSpeedLimitLocal = data.PitSpeedLimitLocal;
            PitSpeedLimitMph = data.PitSpeedLimitMph;
            PlayerClassOpponentsCount = data.PlayerClassOpponentsCount;
            PlayerClassPosition = data.PlayerClassPosition;
            PlayerLeaderboardPosition = data.PlayerLeaderboardPosition;
            PlayerName = data.PlayerName;
            Position = data.Position;
            PositionLightsActive = data.PositionLightsActive;
            PushToPassActivationsRemaining = data.PushToPassActivationsRemaining;
            PushToPassActive = data.PushToPassActive;
            RainLightsActive = data.RainLightsActive;
            RearAntiRollBarLevel = data.RearAntiRollBarLevel;
            RearTyreCompound = data.RearTyreCompound;
            Redline = data.Redline;
            RelativeCarCoordinates = (double[])data.RelativeCarCoordinates?.Clone();
            RemainingLaps = data.RemainingLaps;
            ReplayMode = data.ReplayMode;
            ReportedTrackLength = data.ReportedTrackLength;
            ReverseLightsActive = data.ReverseLightsActive;
            RoadTemperature = data.RoadTemperature;
            RollChangeVelocity = data.RollChangeVelocity;
            RollChangeVelocitySanitized = data.RollChangeVelocitySanitized;
            Rpms = data.Rpms;
            Sector1BestLapTime = data.Sector1BestLapTime;
            Sector1BestTime = data.Sector1BestTime;
            Sector1LastLapTime = data.Sector1LastLapTime;
            Sector1Time = data.Sector1Time;
            Sector2BestLapTime = data.Sector2BestLapTime;
            Sector2BestTime = data.Sector2BestTime;
            Sector2LastLapTime = data.Sector2LastLapTime;
            Sector2Time = data.Sector2Time;
            Sector3BestLapTime = data.Sector3BestLapTime;
            Sector3BestTime = data.Sector3BestTime;
            Sector3LastLapTime = data.Sector3LastLapTime;
            SectorDetails = data.SectorDetails;
            SectorsCount = data.SectorsCount;
            SelfsplitDelta = data.SelfsplitDelta;
            SessionFastestLapTime = data.SessionFastestLapTime;
            SessionIsLimitedByLaps = data.SessionIsLimitedByLaps;
            SessionIsLimitedByTime = data.SessionIsLimitedByTime;
            SessionIsPractice = data.SessionIsPractice;
            SessionIsQualifying = data.SessionIsQualifying;
            SessionIsRace = data.SessionIsRace;
            SessionIsTesting = data.SessionIsTesting;
            SessionIsTimeTrial = data.SessionIsTimeTrial;
            SessionIsWarmup = data.SessionIsWarmup;
            SessionLapHistory = data.SessionLapHistory;
            SessionOdo = data.SessionOdo;
            SessionOdoLocalUnit = data.SessionOdoLocalUnit;
            SessionTimeLeft = data.SessionTimeLeft;
            SessionType = data.SessionType;
            SessionTypeName = data.SessionTypeName;
            Spectating = data.Spectating;
            SpeedKmh = data.SpeedKmh;
            SpeedLocal = data.SpeedLocal;
            SpeedLocalUnit = data.SpeedLocalUnit;
            SpeedMph = data.SpeedMph;
            SpotterCarLeft = data.SpotterCarLeft;
            SpotterCarLeftAngle = data.SpotterCarLeftAngle;
            SpotterCarLeftDistance = data.SpotterCarLeftDistance;
            SpotterCarRight = data.SpotterCarRight;
            SpotterCarRightAngle = data.SpotterCarRightAngle;
            SpotterCarRightDistance = data.SpotterCarRightDistance;
            StarterActive = data.StarterActive;
            StartLightsGo = data.StartLightsGo;
            StartLightsPosition = data.StartLightsPosition;
            StartLightsProgress = data.StartLightsProgress;
            StartLightsReady = data.StartLightsReady;
            StartLightsSet = data.StartLightsSet;
            StartLightsState = data.StartLightsState;
            StartLightsTotal = data.StartLightsTotal;
            SteeringInput = data.SteeringInput;
            SteeringWheelAngleDegrees = data.SteeringWheelAngleDegrees;
            StintOdo = data.StintOdo;
            StintOdoLocalUnit = data.StintOdoLocalUnit;
            TCActive = data.TCActive;
            TCCut = data.TCCut;
            TCLevel = data.TCLevel;
            TemperatureUnit = data.TemperatureUnit;
            Throttle = data.Throttle;
            TimeOfDay = data.TimeOfDay;
            TotalLaps = data.TotalLaps;
            TrackCode = data.TrackCode;
            TrackConfig = data.TrackConfig;
            TrackId = data.TrackId;
            TrackIdWithConfig = data.TrackIdWithConfig;
            TrackLength = data.TrackLength;
            TrackName = data.TrackName;
            TrackNameWithConfig = data.TrackNameWithConfig;
            TrackPositionMeters = data.TrackPositionMeters;
            TrackPositionPercent = data.TrackPositionPercent;
            Turbo = data.Turbo;
            TurboBar = data.TurboBar;
            TurboPercent = data.TurboPercent;
            TurnIndicatorLeft = data.TurnIndicatorLeft;
            TurnIndicatorRight = data.TurnIndicatorRight;
            TyreDirtFrontLeft = data.TyreDirtFrontLeft;
            TyreDirtFrontRight = data.TyreDirtFrontRight;
            TyreDirtRearLeft = data.TyreDirtRearLeft;
            TyreDirtRearRight = data.TyreDirtRearRight;
            TyrePressureFrontLeft = data.TyrePressureFrontLeft;
            TyrePressureFrontRight = data.TyrePressureFrontRight;
            TyrePressureRearLeft = data.TyrePressureRearLeft;
            TyrePressureRearRight = data.TyrePressureRearRight;
            TyrePressureUnit = data.TyrePressureUnit;
            TyresDirtyLevelAvg = data.TyresDirtyLevelAvg;
            TyresDirtyLevelMax = data.TyresDirtyLevelMax;
            TyresDirtyLevelMin = data.TyresDirtyLevelMin;
            TyresTemperatureAvg = data.TyresTemperatureAvg;
            TyresTemperatureMax = data.TyresTemperatureMax;
            TyresTemperatureMin = data.TyresTemperatureMin;
            TyresWearAvg = data.TyresWearAvg;
            TyresWearMax = data.TyresWearMax;
            TyresWearMin = data.TyresWearMin;
            TyreTemperatureFrontLeft = data.TyreTemperatureFrontLeft;
            TyreTemperatureFrontLeftInner = data.TyreTemperatureFrontLeftInner;
            TyreTemperatureFrontLeftMiddle = data.TyreTemperatureFrontLeftMiddle;
            TyreTemperatureFrontLeftOuter = data.TyreTemperatureFrontLeftOuter;
            TyreTemperatureFrontRight = data.TyreTemperatureFrontRight;
            TyreTemperatureFrontRightInner = data.TyreTemperatureFrontRightInner;
            TyreTemperatureFrontRightMiddle = data.TyreTemperatureFrontRightMiddle;
            TyreTemperatureFrontRightOuter = data.TyreTemperatureFrontRightOuter;
            TyreTemperatureRearLeft = data.TyreTemperatureRearLeft;
            TyreTemperatureRearLeftInner = data.TyreTemperatureRearLeftInner;
            TyreTemperatureRearLeftMiddle = data.TyreTemperatureRearLeftMiddle;
            TyreTemperatureRearLeftOuter = data.TyreTemperatureRearLeftOuter;
            TyreTemperatureRearRight = data.TyreTemperatureRearRight;
            TyreTemperatureRearRightInner = data.TyreTemperatureRearRightInner;
            TyreTemperatureRearRightMiddle = data.TyreTemperatureRearRightMiddle;
            TyreTemperatureRearRightOuter = data.TyreTemperatureRearRightOuter;
            TyreWearFrontLeft = data.TyreWearFrontLeft;
            TyreWearFrontRight = data.TyreWearFrontRight;
            TyreWearRearLeft = data.TyreWearRearLeft;
            TyreWearRearRight = data.TyreWearRearRight;
            WaterTemperature = data.WaterTemperature;
            WiperLevel = data.WiperLevel;
            WipersActive = data.WipersActive;
            YawChangeVelocity = data.YawChangeVelocity;
            YawChangeVelocitySanitized = data.YawChangeVelocitySanitized;
        }

        public int ABSActive { get; }
        public int ABSLevel { get; }
        public double? AccelerationHeave { get; }
        public double? AccelerationSurge { get; }
        public double? AccelerationSway { get; }
        public double AirTemperature { get; }
        public TimeSpan AllTimeBest { get; }
        public int BeaconActive { get; }
        public Opponent BestLapOpponent { get; }
        public int BestLapOpponentPosition { get; }
        public int BestLapOpponentSameClassPosition { get; }
        public Opponent BestLapSameClassOpponent { get; }
        public TimeSpan BestLapTime { get; }
        public List<BestOpponentSplit> BestSessionSplits { get; }
        public List<BestOpponentSplit> BestSessionSplitsPlayerClass { get; }
        public double? BestSplitDelta { get; }
        public double Brake { get; }
        public double BrakeBias { get; }
        public int BrakeLightsActive { get; }
        public double BrakesTemperatureAvg { get; }
        public double BrakesTemperatureMax { get; }
        public double BrakesTemperatureMin { get; }
        public double BrakeTemperatureFrontLeft { get; }
        public double BrakeTemperatureFrontRight { get; }
        public double BrakeTemperatureRearLeft { get; }
        public double BrakeTemperatureRearRight { get; }
        public string CarClass { get; }
        public double[] CarCoordinates { get; }
        public double CarDamage1 { get; }
        public double CarDamage2 { get; }
        public double CarDamage3 { get; }
        public double CarDamage4 { get; }
        public double CarDamage5 { get; }
        public double CarDamagesAvg { get; }
        public double CarDamagesMax { get; }
        public double CarDamagesMin { get; }
        public string CarId { get; }
        public string CarModel { get; }
        public CarSettings CarSettings { get; }
        public double CarSettings_CurrentDisplayedRPMPercent { get; }
        public double CarSettings_CurrentGearRedLineRPM { get; }
        public int CarSettings_FuelAlertActive { get; }
        public int CarSettings_FuelAlertEnabled { get; }
        public double CarSettings_FuelAlertFuelRemainingLaps { get; }
        public double CarSettings_FuelAlertLaps { get; }
        public double CarSettings_MaxFUEL { get; }
        public int CarSettings_MaxGears { get; }
        public double CarSettings_MaxRPM { get; }
        public double CarSettings_MinimumShownRPM { get; }
        public double CarSettings_RedLineDisplayedPercent { get; }
        public double CarSettings_RedLineRPM { get; }
        public int CarSettings_RPMRedLinePerGearOverride { get; }
        public double CarSettings_RPMRedLineReached { get; }
        public double CarSettings_RPMRedLineSetting { get; }
        public double CarSettings_RPMShiftLight1 { get; }
        public double CarSettings_RPMShiftLight2 { get; }
        public double Clutch { get; }
        public int CompletedLaps { get; }
        public int CruiseControlActive { get; }
        public double CruiseControlSpeedKmh { get; }
        public double CruiseControlSpeedLocal { get; }
        public double CruiseControlSpeedMph { get; }
        public int CurrentLap { get; }
        public TimeSpan CurrentLapTime { get; }
        public int CurrentSectorIndex { get; }
        public double? DeltaToAllTimeBest { get; }
        public double? DeltaToSessionBest { get; }
        public double DifferentialEntryPercent { get; }
        public double DifferentialExitPercent { get; }
        public double DifferentialMiddlePercent { get; }
        public double DifferentialOffThrottlePercent { get; }
        public double DifferentialOnThrottlePercent { get; }
        public double DraftEstimate { get; }
        public int DRSAvailable { get; }
        public int DRSEnabled { get; }
        public double DRSOpenPercent { get; }
        public int EngineBrakeLevel { get; }
        public int EngineIgnitionOn { get; }
        public int EngineMap { get; }
        public int EngineStarted { get; }
        public double EngineTorque { get; }
        public double ERSBatteryMax { get; }
        public double ERSBatteryPercent { get; }
        public double ERSBatteryStored { get; }
        public int ERSDeployMode { get; }
        public int ERSDeployModeHigh { get; }
        public int ERSDeployModeLow { get; }
        public int ERSDeployModeMedium { get; }
        public int ERSDeployModeNone { get; }
        public int ERSDeployModeOvertake { get; }
        public int ERSDeployModeQualifying { get; }
        public double ERSMax { get; }
        public int ERSOvertakeActive { get; }
        public double ERSPercent { get; }
        public double ERSStored { get; }
        public double? EstimatedFuelRemaingLaps { get; }
        public FeedbackData FeedbackData { get; }
        public double FilteredRpms { get; }
        public double FilteredSpeedKmh { get; }
        public double FilteredSpeedLocal { get; }
        public double FilteredSpeedMph { get; }
        public int Flag_Black { get; }
        public int Flag_Blue { get; }
        public int Flag_Checkered { get; }
        public int Flag_Debris { get; }
        public int Flag_Disqualified { get; }
        public int Flag_FullCourseCaution { get; }
        public int Flag_FurledBlack { get; }
        public int Flag_Green { get; }
        public string Flag_Name { get; }
        public int Flag_OneLapToGreen { get; }
        public int Flag_Orange { get; }
        public int Flag_Red { get; }
        public int Flag_White { get; }
        public int Flag_Yellow { get; }
        public int FrontAntiRollBarLevel { get; }
        public string FrontTyreCompound { get; }
        public double Fuel { get; }
        public int FuelMixtureLevel { get; }
        public double FuelPercent { get; }
        public double FuelRaw { get; }
        public string FuelUnit { get; }
        public string Gear { get; }
        public double GlobalAccelerationG { get; }
        public double? GroundSpeedKmH { get; }
        public double? GroundSpeedLocal { get; }
        public TimeSpan GuessedElaspedGameTime { get; }
        public double Handbrake { get; }
        public bool HasMultipleClassOpponents { get; }
        public int HazardLightsActive { get; }
        public int HeadlightFlashActive { get; }
        public int HeadlightsActive { get; }
        public int HighBeamActive { get; }
        public int HornActive { get; }
        public double InstantConsumption_L100KM { get; }
        public double InstantConsumption_MPG_UK { get; }
        public double InstantConsumption_MPG_US { get; }
        public bool IsGameReplay { get; }
        public int IsInPit { get; }
        public int IsInPitLane { get; }
        public double IsInPitSince { get; }
        public bool IsLapValid { get; }
        public bool IsSessionRestart { get; }
        public bool LapInvalidated { get; }
        public TimeSpan LastCompletedSectorTime { get; }
        public TimeSpan LastCompletedSectorTimeAnyLap { get; }
        public TimeSpan LastLapTime { get; }
        public double LastLapTyreWearFrontLeft { get; }
        public double LastLapTyreWearFrontRight { get; }
        public double LastLapTyreWearRearLeft { get; }
        public double LastLapTyreWearRearRight { get; }
        public double LastPitStopDuration { get; }
        public TimeSpan LastSectorTime { get; }
        public TimeSpan LastSectorTimeAnyLap { get; }
        public int LowBeamActive { get; }
        public bool MapAllowed { get; }
        public double MaxEngineTorque { get; }
        public double MaxFuel { get; }
        public double MaxRpm { get; }
        public double MaxSpeedKmh { get; }
        public double MaxSpeedLocal { get; }
        public double MaxSpeedMph { get; }
        public double MaxTurbo { get; }
        public double MaxTurboBar { get; }
        public double OilPressure { get; }
        public string OilPressureUnit { get; }
        public double OilTemperature { get; }
        public List<Opponent> Opponents { get; }
        public List<Opponent> OpponentsAheadOnTrack { get; }
        public List<Opponent> OpponentsAheadOnTrackPlayerClass { get; }
        public List<Opponent> OpponentsBehindOnTrack { get; }
        public List<Opponent> OpponentsBehindOnTrackPlayerClass { get; }
        public List<LeaderboardCarClassDescription> OpponentsClassses { get; }
        public int OpponentsCount { get; }
        public List<Opponent> OpponentsPlayerClass { get; }
        public double OrientationPitch { get; }
        public double OrientationPitchAcceleration { get; }
        public double OrientationPitchSanitized { get; }
        public double OrientationRoll { get; }
        public double OrientationRollAcceleration { get; }
        public double OrientationRollSanitized { get; }
        public double OrientationYaw { get; }
        public double OrientationYawAcceleration { get; }
        public double OrientationYawSanitized { get; }
        public double OrientationYawVelocity { get; }
        public double OrientationYawWorld { get; }
        public DateTime PacketTime { get; }
        public int ParkingBrakeActive { get; }
        public double? PitchChangeVelocity { get; }
        public double? PitchChangeVelocitySanitized { get; }
        public int PitLimiterOn { get; }
        public double? PitLimiterSpeed { get; }
        public double? PitLimiterSpeedMs { get; }
        public double? PitSpeedLimitKmh { get; }
        public double? PitSpeedLimitLocal { get; }
        public double? PitSpeedLimitMph { get; }
        public int PlayerClassOpponentsCount { get; }
        public int PlayerClassPosition { get; }
        public int PlayerLeaderboardPosition { get; }
        public string PlayerName { get; }
        public int Position { get; }
        public int PositionLightsActive { get; }
        public int PushToPassActivationsRemaining { get; }
        public bool? PushToPassActive { get; }
        public int RainLightsActive { get; }
        public int RearAntiRollBarLevel { get; }
        public string RearTyreCompound { get; }
        public double Redline { get; }
        public double[] RelativeCarCoordinates { get; }
        public int RemainingLaps { get; }
        public string ReplayMode { get; }
        public double ReportedTrackLength { get; }
        public int ReverseLightsActive { get; }
        public double RoadTemperature { get; }
        public double? RollChangeVelocity { get; }
        public double? RollChangeVelocitySanitized { get; }
        public double Rpms { get; }
        public TimeSpan? Sector1BestLapTime { get; }
        public TimeSpan? Sector1BestTime { get; }
        public TimeSpan? Sector1LastLapTime { get; }
        public TimeSpan? Sector1Time { get; }
        public TimeSpan? Sector2BestLapTime { get; }
        public TimeSpan? Sector2BestTime { get; }
        public TimeSpan? Sector2LastLapTime { get; }
        public TimeSpan? Sector2Time { get; }
        public TimeSpan? Sector3BestLapTime { get; }
        public TimeSpan? Sector3BestTime { get; }
        public TimeSpan? Sector3LastLapTime { get; }
        public ReadOnlyCollection<SectorHistoryEntry> SectorDetails { get; }
        public int? SectorsCount { get; }
        public double? SelfsplitDelta { get; }
        public TimeSpan SessionFastestLapTime { get; }
        public bool? SessionIsLimitedByLaps { get; }
        public bool? SessionIsLimitedByTime { get; }
        public bool? SessionIsPractice { get; }
        public bool? SessionIsQualifying { get; }
        public bool? SessionIsRace { get; }
        public bool? SessionIsTesting { get; }
        public bool? SessionIsTimeTrial { get; }
        public bool? SessionIsWarmup { get; }
        public List<LapHistoryEntry> SessionLapHistory { get; }
        public double SessionOdo { get; }
        public double SessionOdoLocalUnit { get; }
        public TimeSpan SessionTimeLeft { get; }
        public string SessionType { get; }
        public string SessionTypeName { get; }
        public bool Spectating { get; }
        public double SpeedKmh { get; }
        public double SpeedLocal { get; }
        public string SpeedLocalUnit { get; }
        public double SpeedMph { get; }
        public int SpotterCarLeft { get; }
        public double SpotterCarLeftAngle { get; }
        public double SpotterCarLeftDistance { get; }
        public int SpotterCarRight { get; }
        public double SpotterCarRightAngle { get; }
        public double SpotterCarRightDistance { get; }
        public int StarterActive { get; }
        public int StartLightsGo { get; }
        public int StartLightsPosition { get; }
        public double StartLightsProgress { get; }
        public int StartLightsReady { get; }
        public int StartLightsSet { get; }
        public StartLightsState StartLightsState { get; }
        public int StartLightsTotal { get; }
        public double? SteeringInput { get; }
        public double? SteeringWheelAngleDegrees { get; }
        public double StintOdo { get; }
        public double StintOdoLocalUnit { get; }
        public int TCActive { get; }
        public int TCCut { get; }
        public int TCLevel { get; }
        public string TemperatureUnit { get; }
        public double Throttle { get; }
        public TimeSpan? TimeOfDay { get; }
        public int TotalLaps { get; }
        public string TrackCode { get; }
        public string TrackConfig { get; }
        public string TrackId { get; }
        public string TrackIdWithConfig { get; }
        public double TrackLength { get; }
        public string TrackName { get; }
        public string TrackNameWithConfig { get; }
        public double TrackPositionMeters { get; }
        public double TrackPositionPercent { get; }
        public double Turbo { get; }
        public double TurboBar { get; }
        public double TurboPercent { get; }
        public int TurnIndicatorLeft { get; }
        public int TurnIndicatorRight { get; }
        public double TyreDirtFrontLeft { get; }
        public double TyreDirtFrontRight { get; }
        public double TyreDirtRearLeft { get; }
        public double TyreDirtRearRight { get; }
        public double TyrePressureFrontLeft { get; }
        public double TyrePressureFrontRight { get; }
        public double TyrePressureRearLeft { get; }
        public double TyrePressureRearRight { get; }
        public string TyrePressureUnit { get; }
        public double TyresDirtyLevelAvg { get; }
        public double TyresDirtyLevelMax { get; }
        public double TyresDirtyLevelMin { get; }
        public double TyresTemperatureAvg { get; }
        public double TyresTemperatureMax { get; }
        public double TyresTemperatureMin { get; }
        public double TyresWearAvg { get; }
        public double TyresWearMax { get; }
        public double TyresWearMin { get; }
        public double TyreTemperatureFrontLeft { get; }
        public double TyreTemperatureFrontLeftInner { get; }
        public double TyreTemperatureFrontLeftMiddle { get; }
        public double TyreTemperatureFrontLeftOuter { get; }
        public double TyreTemperatureFrontRight { get; }
        public double TyreTemperatureFrontRightInner { get; }
        public double TyreTemperatureFrontRightMiddle { get; }
        public double TyreTemperatureFrontRightOuter { get; }
        public double TyreTemperatureRearLeft { get; }
        public double TyreTemperatureRearLeftInner { get; }
        public double TyreTemperatureRearLeftMiddle { get; }
        public double TyreTemperatureRearLeftOuter { get; }
        public double TyreTemperatureRearRight { get; }
        public double TyreTemperatureRearRightInner { get; }
        public double TyreTemperatureRearRightMiddle { get; }
        public double TyreTemperatureRearRightOuter { get; }
        public double TyreWearFrontLeft { get; }
        public double TyreWearFrontRight { get; }
        public double TyreWearRearLeft { get; }
        public double TyreWearRearRight { get; }
        public double WaterTemperature { get; }
        public int WiperLevel { get; }
        public int WipersActive { get; }
        public double? YawChangeVelocity { get; }
        public double? YawChangeVelocitySanitized { get; }
    }
}
