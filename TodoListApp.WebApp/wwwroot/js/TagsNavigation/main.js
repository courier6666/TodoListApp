
function onTagsDropdownButtonClick() {
    let tagsDropdown = document.getElementById("tagsDropdown");

    tagsDropdown.classList.toggle("d-block");
    tagsDropdown.classList.toggle("d-none");
}

let isLoading = false;

function onTagsPageLoading(dropdown) {
    if (dropdown.dataset.hasNextPage && !isLoading) {
        isLoading = true;
        $.ajax({
            type: "GET",
            url: `/TodoTaskTags?page=${(parseInt(dropdown.dataset.page) + 1)}&pageLength=${dropdown.dataset.pageSize}`,
            success: function (result) {
                console.log(result);

                dropdown.dataset.hasNextPage = result.hasNextPage;
                dropdown.dataset.page = result.page;

                result.items.forEach((element) => {
                    let tagLink = document.createElement('a');
                    tagLink.innerHTML = element.tagName;

                    tagLink.href = `/TodoTask?prompt=%23${element.tagName}`;
                    tagLink.className = "nav-link";

                    dropdown.appendChild(tagLink);
                });

                isLoading = false;
            },
            failure: function (result) {
                alert("Failed to load tags: " + result);
                isLoading = false;
            }
        });
    }
}

window.onclick = function (event) {
    if (event.target.id != 'tagsButton') {
        let tagsDropdown = document.getElementById("tagsDropdown");
        document.getElementById("tagsDropdown").classList.remove("d-block");
        document.getElementById("tagsDropdown").classList.add("d-none");
    }
}

document.getElementById("tagsDropdown").addEventListener("scroll", function () {
    let dropdown = this;

    if (dropdown.scrollTop + dropdown.clientHeight >= dropdown.scrollHeight) {
        onTagsPageLoading(dropdown);
    }
});