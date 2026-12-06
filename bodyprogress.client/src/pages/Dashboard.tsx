import "./Dashboard.css"
import { useEffect, useState } from "react";
import { getMeasurements } from "../services/MeasurementService";
import type { Measurement } from "../types/Measurement";
import { calculateProgress } from "../utils/calculateBodyFatProgress";

function Dashboard(){
    const [measurements, setMeasurements] = useState<Measurement[]>([]);

    useEffect(() => {
        getMeasurements()
            .then(setMeasurements)
            .catch(console.error);
    }, []);

    const startKFA = 36;
    const currentKFA = 35.8;
    const targetKFA = 20;

    const progress = calculateProgress(startKFA, currentKFA, targetKFA);

    return(
        <>
            <span>Dashboard</span>
            <span>Dein Fortschritt auf einem Blick</span>
            <progress value={progress} max={100}></progress>
            {measurements.map(measurement => (
                <p key={measurement.id}>{measurement.bodyFat}</p>
            ))}
        </>
    )
}

export default Dashboard;