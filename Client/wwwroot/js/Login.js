

window.authLogin = async (body) =>{
    try{

        const response = await fetch("Api/Auth/FetchSession", {
            method: "POST",
            headers: {"Content-Type": "application/json" },
            body: JSON.stringify(body),
            credentials: "same-origin" 
        })

    }
    catch(e){
        throw new Error(e)
    }
}