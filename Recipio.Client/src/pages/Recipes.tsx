import { useEffect, useState } from "react";
import RecipeCard from "./RecipeCard";
import "./Recipes.css"
import type { Recipes } from "../types/Recipes";
import { getRecipes } from "../services/RecipeService";

function Recipes(){
    const [recipes, setRecipes] = useState<Recipes[]>([]);

    useEffect(() => {
        async function loadRecipes() {
            const data = await getRecipes();
            setRecipes(data);
        }

        loadRecipes();
    }, []);

    return(
        <div className="recipe-overview">
            {
                recipes.map(recipe => (
                    <RecipeCard key={recipe.id} title={recipe.title} instructions={recipe.instructions}/>
                ))
            }
        </div>
    )
}

export default Recipes;