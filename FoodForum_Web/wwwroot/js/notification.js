const container = document.getElementById("notifList");

async function notifBtnFilter(filter = 0) {
    try {
        let isShowNotifDropDown = true;
        const notifPreview = document.querySelector(".notification-preview");
        if (notifPreview) {
            isShowNotifDropDown = false;
            await notifPageFullChange(filter, isShowNotifDropDown);
        }
        await notifDropDownChange(filter, isShowNotifDropDown);
        window.filter = filter;
    } catch (err) {
        console.error("Lỗi khi load notifications:", err);
    }
}

async function notifPageFullChange(filter, isShowNotifDropDown) {
    const response = await fetch(`/Notification/Component?viewName=NotificationListIndexPage&filter=${filter}&pageSize=10&showDropDown=${isShowNotifDropDown}`, {
        method: "GET",
        headers: { "X-Requested-With": "XMLHttpRequest" }
    });
    if (!response.ok) throw new Error("Network error");
    const notifPagehtml = await response.text();
    if (notifPagehtml) {
        notifPreview.innerHTML = notifPagehtml;
    }
}

async function notifDropDownChange(filter, isShowNotifDropDown) {
    const response = await fetch(`/Notification/Component?viewName=NotificationList&filter=${filter}&pageSize=5&showDropDown=${isShowNotifDropDown}`, {
        method: "GET",
        headers: { "X-Requested-With": "XMLHttpRequest" }
    });
    if (!response.ok) throw new Error("Network error");
    const html = await response.text();
    if (html) {
        container.innerHTML = html;
    }
}

const connection = new signalR.HubConnectionBuilder()
    .withUrl("/hub/notifHub")
    .withAutomaticReconnect()
    .configureLogging(signalR.LogLevel.None)
    .build();

connection.on("ReceiveNotification", (data) => {
    notifBtnFilter(window.filter);
});

connection.start().catch(err => console.error(err));