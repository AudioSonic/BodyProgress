import "./BottomNavigation.css"
import { NavLink } from 'react-router-dom';
import IconRecipes from '../../assets/icon_recipe.svg'
import IconShoppingList from '../../assets/icon_cart.svg'

function BottomNavigation(){
    return(
        <nav className="bottom-navigation">

            <NavLink to="/recipes" className="navigation-button">
                <img className="navigation-icon" src={IconRecipes}/>
            </NavLink>

            <NavLink to="/shoppinglist" className="navigation-button">
                <img className="navigation-icon" src={IconShoppingList}/>
            </NavLink>
        </nav>
    )
}

export default BottomNavigation;