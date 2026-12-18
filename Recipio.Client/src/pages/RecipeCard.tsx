import "./RecipeCard.css"
import type { Recipes } from "../types/Recipes";
import StarIcon from "./icons/StarIcon";
import ExampleImage from "../assets/chicken-curry.jpg"

function RecipeCard(props: Recipes){
    return(
    <div className="recipe-card">
        <div className="recipe-image-container">
            <img src={ExampleImage} alt={props.title} />

            <button>
                <StarIcon filled={false} />
            </button>
        </div>

        <div className="recipe-card-content">
            <span>{props.title}</span>
        </div>
    </div>
    )
}

export default RecipeCard;