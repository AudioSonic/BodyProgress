import "./MainLayout.css"
import { Outlet } from 'react-router-dom';

import Header from './Header';
import BottomNavigation from './BottomNavigation';


function MainLayout(){
    return(
        <>
        <div className="app">
            <Header />

            <main className="app-content">
                <Outlet />
            </main>

            <BottomNavigation />
        </div>
        </>
    )
}

export default MainLayout;