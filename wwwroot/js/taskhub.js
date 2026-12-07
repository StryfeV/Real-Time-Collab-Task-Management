const connection = new signalR.HubConnectionBuilder()
    .withUrl("/taskHub")
    .withAutomaticReconnect()
    .build();

connection.on("TaskCreated", function (task) {
    showNotification("A task was created.");
    location.reload();
});

connection.on("TaskUpdated", function (task) {
    showNotification("A task was updated.");
    location.reload();
});

connection.on("TaskDeleted", function (id) {
    showNotification("A task was deleted.");
    location.reload();
});

connection.start()
    .then(function () {
        console.log("Connected to TaskHub.");
    })
    .catch(function (error) {
        console.error("SignalR connection error:", error);
    });

function showNotification(message) {
    alert(message);
}