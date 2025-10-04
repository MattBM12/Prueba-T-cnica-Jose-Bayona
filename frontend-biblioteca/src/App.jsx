import React, { useState } from 'react';
import axios from 'axios'; 

const API_BASE_URL = 'http://localhost:5000/api/prestamos'; 

/**
 * Componente para el registro de préstamos de la aplicación Backoffice.
 */
const RegistroPrestamos = () => {
  // Estado para manejar los datos del formulario
  const [formData, setFormData] = useState({
    idCliente: '',
    idUsuarioRegistro: 1, // ID del empleado de la biblioteca logueado (simulado)
    idsEjemplaresInput: '', // String de IDs separados por coma (ej: "1, 3, 5")
    diasPrestamo: 30, // Máximo 30 días, según validación de lógica de negocio
  });

  const [mensaje, setMensaje] = useState({ type: '', text: '' });
  const [cargando, setCargando] = useState(false);

  const handleChange = (e) => {
    const { name, value } = e.target;
    setFormData(prev => ({ ...prev, [name]: value }));
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setCargando(true);
    setMensaje({ type: '', text: '' });

    const idsEjemplaresArray = formData.idsEjemplaresInput
      .split(',')
      .map(id => parseInt(id.trim()))
      .filter(id => !isNaN(id));

    if (idsEjemplaresArray.length === 0) {
      setMensaje({ type: 'error', text: 'Debe ingresar al menos un ID de ejemplar válido.' });
      setCargando(false);
      return;
    }
    
    const prestamoDto = {
      idCliente: parseInt(formData.idCliente),
      idUsuarioRegistro: formData.idUsuarioRegistro,
      idsEjemplares: idsEjemplaresArray,
      diasPrestamo: parseInt(formData.diasPrestamo),
    };

    try {
      const response = await axios.post(API_BASE_URL, prestamoDto);
      
      if (response.status === 201) {
        setMensaje({ 
          type: 'success', 
          text: `✅ Préstamo registrado (Transacción #${response.data.idTransaccion}). Recuerde devolver antes de ${new Date(response.data.detalles[0].fechaDevolucionEsperada).toLocaleDateString()}.` 
        });
        setFormData(prev => ({ ...prev, idsEjemplaresInput: '', idCliente: '' }));
      }
    } catch (error) {
      let errorMessage = '❌ Error al procesar la solicitud.';

      if (error.response && error.response.data && error.response.data.Error) {
        errorMessage = `❌ ${error.response.data.Error}`;
      } else if (error.message) {
        errorMessage += ` Detalle: ${error.message}`;
      }

      setMensaje({ type: 'error', text: errorMessage });
    } finally {
      setCargando(false);
    }
  };

  return (
    <div style={styles.container}>
      <h2>Registro de Préstamos de Libros</h2>
      
      <div style={styles.userInfo}>
        <p>Registrado por: <strong>Usuario ID {formData.idUsuarioRegistro}</strong></p>
      </div>

      <form onSubmit={handleSubmit} style={styles.form}>
        
        {/* Campo ID Cliente */}
        <div style={styles.group}>
          <label htmlFor="idCliente">ID Cliente (Persona que alquila):</label>
          <input
            type="number"
            id="idCliente"
            name="idCliente"
            value={formData.idCliente}
            onChange={handleChange}
            placeholder="Ej: 1"
            required
            style={styles.input}
          />
        </div>

        {/* Campo IDs Ejemplares */}
        <div style={styles.group}>
          <label htmlFor="idsEjemplaresInput">IDs Ejemplares (separados por coma):</label>
          <input
            type="text"
            id="idsEjemplaresInput"
            name="idsEjemplaresInput"
            placeholder="Ej: 1, 3, 5"
            value={formData.idsEjemplaresInput}
            onChange={handleChange}
            required
            style={styles.input}
          />
          <small>Ingrese el ID único de cada copia física del libro.</small>
        </div>

        {/* Campo Días Préstamo */}
        <div style={styles.group}>
          <label htmlFor="diasPrestamo">Días de Préstamo (Máx 30):</label>
          <input
            type="number"
            id="diasPrestamo"
            name="diasPrestamo"
            value={formData.diasPrestamo}
            onChange={handleChange}
            min="1"
            max="30"
            required
            style={styles.input}
          />
        </div>

        <button type="submit" disabled={cargando} style={styles.button}>
          {cargando ? 'Registrando...' : 'Registrar Préstamo'}
        </button>
      </form>

      {/* Mensajes de feedback */}
      {mensaje.text && (
        <div 
          style={{ 
            ...styles.message, 
            backgroundColor: mensaje.type === 'success' ? '#d4edda' : '#f8d7da',
            color: mensaje.type === 'success' ? '#155724' : '#721c24'
          }}
        >
          {mensaje.text}
        </div>
      )}
    </div>
  );
};

const styles = {
  container: {
    maxWidth: '500px',
    margin: '50px auto',
    padding: '20px',
    border: '1px solid #007bff',
    borderRadius: '8px',
    boxShadow: '0 4px 8px rgba(0,0,0,0.2)',
  },
  userInfo: {
    marginBottom: '20px',
    padding: '10px',
    backgroundColor: '#f8f9fa',
    borderRadius: '4px',
    borderLeft: '4px solid #007bff'
  },
  form: {
    display: 'flex',
    flexDirection: 'column',
    gap: '15px',
  },
  group: {
    display: 'flex',
    flexDirection: 'column',
  },
  input: {
    padding: '10px',
    borderRadius: '4px',
    border: '1px solid #ccc',
    marginTop: '5px',
  },
  button: {
    padding: '12px 15px',
    backgroundColor: '#007bff',
    color: 'white',
    border: 'none',
    borderRadius: '4px',
    cursor: 'pointer',
    marginTop: '10px',
    fontSize: '16px',
    fontWeight: 'bold',
  },
  message: {
    padding: '15px',
    borderRadius: '4px',
    marginTop: '20px',
    textAlign: 'left',
    border: '1px solid',
  }
};

export default RegistroPrestamos;