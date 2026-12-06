import "./Dashboard.css"
import { useEffect, useState } from "react";
import { getMeasurements } from "../services/MeasurementService";
import type { Measurement } from "../types/Measurement";
import { getUserProfile } from "../services/UserProfileService";
import type { UserProfile } from "../types/UserProfile";
import { calculateBodyFatProgress } from "../utils/calculations";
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

    const startKFA = userProfile.currentBodyFat;
    const currentKFA = measurements[measurements.length-1].bodyFat;
    const targetKFA = userProfile.bodyFatGoal;
    const beginDate = formatDate(userProfile.beginnDate);

    const progress = calculateBodyFatProgress(startKFA, currentKFA, targetKFA);

    return(
        <>
            <h1>Dashboard</h1>
            <span>Dein Fortschritt auf einem Blick</span>
            <div className="bodyfat-overview">
                <progress className="bodyfat-progressbar" value={progress} max={100}></progress>
                <span>{currentKFA}%</span>
                <span>Ziel: unter {targetKFA}%</span>
                <span>seit {beginDate}</span>
            </div>
        </>
    )
}

export default Dashboard;