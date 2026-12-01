window.addEventListener("DOMContentLoaded", () => {
    const vm = new ListadoDocentesViewModel();
    ko.applyBindings(vm);

    vm.init();
});

function ListadoDocentesViewModel() {
    const self = this;

    this.registros = ko.observableArray([]);

    const obtenerDocentes = async () => {
        const respuesta = await fetch("http://localhost:5000/docentes");

        if (respuesta.ok) {
            const datos = await respuesta.json();
            const registros = datos.map(docente => {
                return {
                    ...docente,
                    NombreCompleto: docente.Paterno + " " + docente.Materno + " " + docente.Nombre
                };
            });

            self.registros(registros);
        }
    };

    this.init = () => {
        obtenerDocentes();
    };
}
