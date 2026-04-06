
let stockSymbolElement = document.getElementById("StockSymbol");
let finnhubTokenElement = document.getElementById("FinnhubToken");
let socket = new WebSocket(`wss://ws.finnhub.io?token=${finnhubTokenElement.value}`);

socket.addEventListener('open', function (event) {
    socket.send(JSON.stringify({ "type": "subscribe", "symbol": stockSymbolElement.value }));
});
socket.addEventListener('message', function (event) {
    
    let eventData = JSON.parse(event.data);
    if (eventData.type != "trade") {
        $(".price").text("Error");
    }
    else {
        let updatedPrice = JSON.parse(event.data).data[0].p;
        $(".price").text(updatedPrice.toFixed(2)); 
    }
});

let unsubscribe = function (stockSymbol) {
    socket.send(JSON.stringify({ "type": "unsubscribe", "symbol": stockSymbol }));
}

window.onunload = function () {
    unsubscribe(stockSymbolElement.value);
}