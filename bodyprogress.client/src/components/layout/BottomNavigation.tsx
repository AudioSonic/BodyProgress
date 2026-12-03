import "./BottomNavigation.css"
import { NavLink } from 'react-router-dom';

function BottomNavigation(){
    return(
        <nav className="bottom-navigation">

            <NavLink to="/dashboard">
                Dashboard
            </NavLink>

            <NavLink to="/progress">
                Verlauf
            </NavLink>

            <NavLink to="/milestones">
                Milestones
            </NavLink>

            <NavLink to="/photos">
                Fotos
            </NavLink>

            <NavLink to="/overview">
                Übersicht
            </NavLink>

        </nav>
    )
}

export default BottomNavigation;