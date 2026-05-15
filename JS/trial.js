
function displayFurniture(containerId,prodName){
    let htmlContent="";
    $.ajax({
        url:prodApi,
         type:"GET",
        success:(product)=>{
            let prod=product.filter((item)=>{
                return item.ProdName==prodName;
            })
             prod.forEach(item => {
       htmlContent += `
        <div class="imges">
            <img src="${item.Image}" alt="${item.ProdName}" loading="lazy">
            <div class="imgprop">
                <p class="img-description">${item.Description}</p>
                <div class="star-container">⭐⭐⭐⭐⭐</div>
                <div><i class="fa-solid fa-indian-rupee-sign"></i> ${item.Price}.00</div>
                <button class="btn-add" onclick="addToCart(${item.ProdID},${item.Qty})">Add To Cart</button>
            </div>
        </div>
        `;
        })
        
        $(containerId).html( htmlContent);// Inject HTML dynamically

        },
         error:(err)=>{
          console.log(" Error: "+err);
    }
    });
}