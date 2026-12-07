import "./Dashboard.css"
import { useEffect, useState } from "react";
import { getMeasurements } from "../services/MeasurementService";
import type { Measurement } from "../types/Measurement";
import { getUserProfile } from "../services/UserProfileService";
import type { UserProfile } from "../types/UserProfile";
import { calculateGoalProgress } from "../utils/calculations";
import { calculateBMI } from "../utils/calculations";
import { formatDate } from "../utils/formatDate";

function Dashboard(){
    const [measurements, setMeasurements] = useState<Measurement[]>([]);
    const [userProfile, setUserProfile] = useState<UserProfile>();

    useEffect(() => {
        getMeasurements()
            .then(setMeasurements)
            .catch(console.error);

        getUserProfile(1)
            .then(setUserProfile)
            .catch(console.error);
    }, []);

    if (!userProfile || measurements.length === 0) {
    return <p>Lade Daten...</p>;
    }

    const currentKFA = measurements[measurements.length-1].bodyFat;
    const currentWeight = measurements[measurements.length-1].weight;
    const lastMeasurement = formatDate(measurements[measurements.length-1].date);

    const startKFA = userProfile.startBodyFat;
    const targetKFA = userProfile.bodyFatGoal;
    const startingWeight = userProfile.startBodyWeight;
    const weightGoal = userProfile.weightGoal;
    const userHeight = userProfile.height;
    const beginDate = formatDate(userProfile.beginnDate);

    const bodyFatProgress = calculateGoalProgress(startKFA, currentKFA, targetKFA);
    const bodyWeightProgress = calculateGoalProgress(startingWeight, currentWeight, weightGoal);
    const BMI = calculateBMI(currentWeight, userHeight / 100).toFixed(1);

    return(
        <>
            <h1>Dashboard</h1>
            <span>Dein Fortschritt auf einem Blick</span>
            <div className="bodyfat-overview">
                <progress className="bodyfat-progressbar" value={bodyFatProgress} max={100}></progress>
                <span>{currentKFA}%</span>
                <span>Ziel: unter {targetKFA}%</span>
                <span>seit {beginDate}</span>
            </div>

            <div className="bodyweight-overview">
                <span>Gewicht</span>
                <div className="bodyweight-details">
                    <span>{currentWeight} kg</span>
                    <span>{currentWeight - startingWeight} kg</span>
                </div>

                <div className="progress-bar">
                    <progress className="bodyweight-progressbar" value={bodyWeightProgress} max={100}></progress>
                </div>

                <div className="bodyweight-details">
                    <span>Start: {startingWeight} kg</span>
                    <span>Ziel: {weightGoal} kg</span>
                </div>

                <div className="dashboard-measurements">
                    <div className="BMI-Overview">
                        <span>BMI</span>
                        <span>{BMI}</span>
                    </div>

                    <div className="last-measurement">
                        <span>Letzte Messung</span>
                        <span>{lastMeasurement}</span>
                    </div>

                    <div className="next-milestone">
                        <span>Nächster Milestone</span>
                        <span>105 kg</span>
                    </div>
                </div>

            </div>
        </>
    )
}

export default Dashboard;