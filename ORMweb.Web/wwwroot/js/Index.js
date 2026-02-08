$(() => {
    setInterval(function () {
        $('.likesCount').each(function () {
            const imageId = $(this).data('id');
            const element = $(this);

            $.get(`/home/GetLikes?id=${imageId}`, function (likes) {
                element.text(likes);
            });
        });
    }, 2000);
});