$(() => {
    const likeButton = document.getElementById('likeButton');

    function UpdateLikes() {
        const imageId = likeButton.dataset['imageId'];

        $.post(`/home/Likes?id=${imageId}`, function (likes) {
            $('#likesCount').html(likes + ' <span>likes</span>');
        });
    }

    $('#likeButton').on('click', function () {
        UpdateLikes();
        $(this).prop('disabled', true);
    });

    setInterval(function () {
        const imageId = likeButton.dataset['imageId'];

        $.get(`/home/GetLikes?id=${imageId}`, function (likes) {
            $('#likesCount').html(likes + ' <span>likes</span>');
        });
    }, 2000);
});