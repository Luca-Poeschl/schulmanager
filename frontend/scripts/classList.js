function fillClassList(data) {
    const classList = document.getElementById("classes");
    classList.innerHTML = "";
    data.forEach((class_) => {
        const element = document.createElement("option");
        element.value = class_.name;
        element.innerText = class_.name;
        classList.appendChild(element);
    });
}

export { fillClassList }