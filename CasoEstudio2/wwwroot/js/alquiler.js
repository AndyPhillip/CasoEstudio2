$(function () {

    $("#IdCasa").on("change", function () {
        const idSeleccionado = $(this).val();
        const casa = casasDisponibles.find(c => c.idCasa == idSeleccionado);

        $("#PrecioCasa").val(casa ? casa.precioCasa : "");
    });

    $("#AlquilerForm").validate({
        rules: {
            IdCasa: {
                required: true
            },
            UsuarioAlquiler: {
                required: true
            }
        },
        messages: {
            IdCasa: {
                required: "Debe seleccionar una casa"
            },
            UsuarioAlquiler: {
                required: "Campo obligatorio"
            }
        },
        errorElement: "span",
        errorPlacement: function (error, element) {
            error.addClass("text-danger small d-block");
            element.closest(".form-group").after(error);
        },
        highlight: function (element) {
            $(element).addClass("is-invalid");
        },
        unhighlight: function (element) {
            $(element).removeClass("is-invalid").addClass("is-valid");
        },
        submitHandler: function (form) {
            form.submit();
        }
    });

});
