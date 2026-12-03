import { Routes, Route, Navigate } from 'react-router-dom';
import MainLayout from './components/layout/MainLayout';

import Dashboard from './pages/Dashboard';
import Progress from './pages/Progress';
import Milestones from './pages/Milestones';
import Photos from './pages/Photos';
import Overview from './pages/Overview';

function App() {
    return (
        <Routes>
            <Route element={<MainLayout />}>
                <Route path="/" element={<Navigate to="/dashboard" replace />} />
                <Route path="/dashboard" element={<Dashboard />} />
                <Route path="/progress" element={<Progress />} />
                <Route path="/milestones" element={<Milestones />} />
                <Route path="/photos" element={<Photos />} />
                <Route path="/overview" element={<Overview />} />
            </Route>
        </Routes>

    );
}

export default App;