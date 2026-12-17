import { Routes, Route, Navigate } from 'react-router-dom';
import MainLayout from './components/layout/MainLayout';

import Recipes from './pages/Recipes';
import ShoppingList from './pages/ShoppingList';
import NewEntry from './pages/NewEntry'

function App() {
    return (
        <Routes>
            <Route element={<MainLayout />}>
                <Route path="/" element={<Navigate to="/recipes" replace />} />
                <Route path="/recipes" element={<Recipes />} />
                <Route path="/shoppinglist" element={<ShoppingList />} />
            </Route>
        </Routes>

    );
}

export default App;