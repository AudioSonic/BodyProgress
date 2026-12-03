import "./Header.css"
import { Link } from 'react-router-dom';
import Logo from '../../assets/logo.png';

function Header(){
    return(
        <header className="app-header">
            <Link to="/dashboard">
                <img className="header-logo"  src={Logo} alt="Logo" />
            </Link>

            <div className="header-actions">
                <button>Notifications</button>
                <button>Profile</button>
            </div>
        </header>
    )
}

export default Header;