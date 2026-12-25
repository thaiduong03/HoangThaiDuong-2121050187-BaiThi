$(function () {
    const modalElement = document.getElementById("crudModal");
    const modal = bootstrap.Modal.getOrCreateInstance(modalElement);
    const $modalBody = $("#crudModalBody");
    const $feedback = $("#feedback");

    function showFeedback(message, isError = false) {
        $("<div>")
            .addClass(`alert ${isError ? "alert-danger" : "alert-success"} alert-dismissible fade show`)
            .attr("role", isError ? "alert" : "status")
            .text(message)
            .append($("<button>", {
                type: "button",
                class: "btn-close",
                "data-bs-dismiss": "alert",
                "aria-label": "Đóng"
            }))
            .appendTo($feedback.empty());
    }

    function parseValidation() {
        const $form = $modalBody.find("form");
        if ($.validator?.unobtrusive) {
            $form.removeData("validator").removeData("unobtrusiveValidation");
            $.validator.unobtrusive.parse($form);
        }
    }

    function refreshRows() {
        const url = $("#studentRows").data("url");
        return $.ajax({
            url,
            method: "GET",
            headers: { "X-Requested-With": "XMLHttpRequest" }
        }).done(function (html) {
            $("#studentRows").html(html);
            applySearch();
        });
    }

    function applySearch() {
        const query = ($("#studentSearch").val() || "").trim().toLocaleLowerCase();
        let visibleCount = 0;

        $("#studentRows tr[data-search]").each(function () {
            const matches = !query || $(this).attr("data-search").toLocaleLowerCase().includes(query);
            $(this).toggle(matches);
            if (matches) visibleCount++;
        });

        $("#studentRows .no-search-results").remove();
        if (query && visibleCount === 0 && $("#studentRows tr[data-search]").length > 0) {
            $("#studentRows").append(
                $("<tr>", { class: "no-search-results" }).append(
                    $("<td>", {
                        colspan: 8,
                        class: "text-center text-secondary py-5",
                        text: "Không tìm thấy sinh viên phù hợp."
                    })
                )
            );
        }
    }

    $(document).on("click", "[data-modal-url]", function () {
        const $button = $(this);
        $("#crudModalTitle").text($button.data("modal-title"));
        $modalBody.html('<div class="text-center text-secondary py-5"><div class="spinner-border spinner-border-sm me-2" role="status"></div>Đang tải...</div>');
        modal.show();

        $.ajax({
            url: $button.data("modal-url"),
            method: "GET",
            headers: { "X-Requested-With": "XMLHttpRequest" }
        }).done(function (html) {
            $modalBody.html(html);
            parseValidation();
        }).fail(function () {
            $modalBody.html('<div class="alert alert-danger mb-0" role="alert">Không tải được biểu mẫu. Vui lòng thử lại.</div>');
        });
    });

    $(document).on("submit", "#crudModal form", function (event) {
        event.preventDefault();

        const $form = $(this);
        if ($.validator?.unobtrusive && !$form.valid()) {
            return;
        }

        const $submit = $form.find('[type="submit"]').prop("disabled", true);
        $.ajax({
            url: $form.attr("action"),
            method: ($form.attr("method") || "POST").toUpperCase(),
            data: $form.serialize(),
            headers: { "X-Requested-With": "XMLHttpRequest" }
        }).done(function (response) {
            if (response && typeof response === "object" && response.success) {
                modal.hide();
                showFeedback(response.message);
                refreshRows().fail(function () {
                    showFeedback("Đã lưu dữ liệu nhưng không thể tải lại danh sách.", true);
                });
                return;
            }

            $modalBody.html(response);
            parseValidation();
        }).fail(function (xhr) {
            const message = xhr.responseJSON?.message || "Không thể lưu dữ liệu. Vui lòng thử lại.";
            $("<div>", { class: "alert alert-danger", role: "alert", text: message }).prependTo($modalBody);
            $submit.prop("disabled", false);
        });
    });

    $("#studentSearch").on("input", applySearch);
});
