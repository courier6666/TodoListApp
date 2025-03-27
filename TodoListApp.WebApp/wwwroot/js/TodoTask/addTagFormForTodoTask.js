let tagsPanel = document.getElementById("tagsPanel");
let tagNameAddInput = document.getElementById("tagInput");

function onAddNewTagButtonClick() {

    console.log(tagNameAddInput.value);
    if (tagNameAddInput.value === "") {
        return;
    }

    let children = tagsPanel.children;
    let divTag = document.createElement("div");
    divTag.id = 'tag' + children.length.toString();

    let idInput = document.createElement("input");
    idInput.type = "hidden";
    idInput.name = `tagsAdded[${children.length}].Id`;
    idInput.value = "0";

    let tagNameInput = document.createElement("input");
    tagNameInput.type = "hidden";
    tagNameInput.name = `tagsAdded[${children.length}].TagName`;
    tagNameInput.value = tagNameAddInput.value;

    let button = document.createElement("button");
    button.type = "button";
    button.className = "badge bg-primary text-white py-2 px-3 mb-2";
    button.innerHTML = tagNameAddInput.value;

    let childIndex = children.length;
    button.onclick = function () { onRemoveTagButtonClick(childIndex) };

    divTag.appendChild(idInput);
    divTag.appendChild(tagNameInput);
    divTag.appendChild(button);

    tagsPanel.appendChild(divTag);

    tagNameAddInput.value = "";
}

function onRemoveTagButtonClick(index) {
    console.log(index);

    for (let i = index + 1; i < tagsPanel.children.length; ++i) {
        let child = tagsPanel.children[i];
        child.id = 'tag' + (i - 1).toString();

        let idInput = child.children[0];
        idInput.name = `tagsAdded[${i - 1}].Id`;

        let tagNameInput = child.children[1];
        tagNameInput.name = `tagsAdded[${i - 1}].TagName`;

        let button = child.children[2];
        button.onclick = function () { onRemoveTagButtonClick(i - 1) };
    }


    tagsPanel.removeChild(tagsPanel.childNodes[index]);
}