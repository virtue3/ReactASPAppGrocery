import React, { useState, useEffect } from 'react';
import { Form, Button, Alert, Table, Modal } from 'react-bootstrap';
import { ApiException, GroceryItemModel } from '../api/generated-api';
import { apiClient } from '../api/apiClient';

export default function GroceryItemForm() {
    const [items, setItems] = useState<GroceryItemModel[]>([]);
    const [formData, setFormData] = useState<GroceryItemModel>(new GroceryItemModel());
    const [editingId, setEditingId] = useState<number | null>(null);
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState<string>('');
    const [success, setSuccess] = useState<string>('');
    const [showDeleteModal, setShowDeleteModal] = useState(false);
    const [deleteId, setDeleteId] = useState<number | null>(null);

    useEffect(() => {
        fetchItems();
    }, []);

    const fetchItems = async () => {
        try {
            setLoading(true);
            const result = await apiClient.getGroceryItems();
            setItems(result);
        } catch (_err) {
            setError('Failed to fetch grocery items');
        } finally {
            setLoading(false);
        }
    };

    const handleInputChange = (e: React.ChangeEvent<HTMLInputElement>) => {
        const { name, value } = e.target;
        setFormData(prev => {
            const newData = new GroceryItemModel(prev);
            (newData as any)[name] = name === 'price' || name === 'quantity' || name === 'upc' 
                ? (value === '' ? undefined : Number(value))
                : value;
            return newData;
        });
    };

    const handleSubmit = async (e: React.FormEvent) => {
        e.preventDefault();
        setError('');
        setSuccess('');
        
        try {
            setLoading(true);
            try {
                if (editingId) {
                    await apiClient.updateGroceryItem(editingId, formData);
                    setSuccess('Grocery item updated successfully');
                } else {
                    await apiClient.createGroceryItem(formData);
                    setSuccess('Grocery item created successfully');
                }
            } catch (err) {
                // dont propagate any 2xx as error
                if(err instanceof ApiException && (err.status < 200 || err.status >= 300)){
                    setError(editingId ? 'Failed to update grocery item' : 'Failed to create grocery item');
                }
            }
            
            resetForm();    
            await fetchItems();
        } catch (err) {
            setError(editingId ? 'Failed to update grocery item' : 'Failed to create grocery item');
        } finally {
            setLoading(false);
        }
    };

    const handleEdit = (item: GroceryItemModel) => {
        setFormData(item);
        setEditingId(item.id || null);
    };

    const handleDelete = async () => {
        if (!deleteId) return;
        
        try {
            setLoading(true);
            await apiClient.deleteGroceryItem(deleteId);
            setSuccess('Grocery item deleted successfully');
            await fetchItems();
        } catch (err) {
            setError('Failed to delete grocery item');
        } finally {
            setLoading(false);
            setShowDeleteModal(false);
            setDeleteId(null);
        }
    };

    const resetForm = () => {
        setFormData(new GroceryItemModel());
        setEditingId(null);
    };

    const confirmDelete = (id: number) => {
        setDeleteId(id);
        setShowDeleteModal(true);
    };

    return (
        <div>
            <h3>{editingId ? 'Edit' : 'Create'} Grocery Item</h3>
            
            {error && <Alert variant="danger">{error}</Alert>}
            {success && <Alert variant="success">{success}</Alert>}
            
            <Form onSubmit={handleSubmit} className="mb-4">
                <div className="row">
                    <div className="col-md-6">
                        <Form.Group className="mb-3">
                            <Form.Label>Name *</Form.Label>
                            <Form.Control
                                type="text"
                                name="name"
                                value={formData.name || ''}
                                onChange={handleInputChange}
                                required
                            />
                        </Form.Group>
                    </div>
                    <div className="col-md-6">
                        <Form.Group className="mb-3">
                            <Form.Label>Brand *</Form.Label>
                            <Form.Control
                                type="text"
                                name="brand"
                                value={formData.brand || ''}
                                onChange={handleInputChange}
                                required
                            />
                        </Form.Group>
                    </div>
                </div>
                
                <div className="row">
                    <div className="col-md-4">
                        <Form.Group className="mb-3">
                            <Form.Label>UPC</Form.Label>
                            <Form.Control
                                type="number"
                                name="upc"
                                value={formData.upc || ''}
                                onChange={handleInputChange}
                            />
                        </Form.Group>
                    </div>
                    <div className="col-md-4">
                        <Form.Group className="mb-3">
                            <Form.Label>Quantity</Form.Label>
                            <Form.Control
                                type="number"
                                name="quantity"
                                value={formData.quantity || ''}
                                onChange={handleInputChange}
                            />
                        </Form.Group>
                    </div>
                    <div className="col-md-4">
                        <Form.Group className="mb-3">
                            <Form.Label>Unit *</Form.Label>
                            <Form.Control
                                type="text"
                                name="unit"
                                value={formData.unit || ''}
                                onChange={handleInputChange}
                                required
                            />
                        </Form.Group>
                    </div>
                </div>
                
                <div className="row">
                    <div className="col-md-6">
                        <Form.Group className="mb-3">
                            <Form.Label>Category *</Form.Label>
                            <Form.Control
                                type="text"
                                name="category"
                                value={formData.category || ''}
                                onChange={handleInputChange}
                                required
                            />
                        </Form.Group>
                    </div>
                    <div className="col-md-6">
                        <Form.Group className="mb-3">
                            <Form.Label>Price</Form.Label>
                            <Form.Control
                                type="number"
                                step="0.01"
                                name="price"
                                value={formData.price || ''}
                                onChange={handleInputChange}
                            />
                        </Form.Group>
                    </div>
                </div>
                
                <Form.Group className="mb-3">
                    <Form.Label>Image URI</Form.Label>
                    <Form.Control
                        type="url"
                        name="imageUri"
                        value={formData.imageUri || ''}
                        onChange={handleInputChange}
                    />
                </Form.Group>
                
                <div className="d-flex gap-2">
                    <Button type="submit" variant="primary" disabled={loading}>
                        {loading ? 'Processing...' : (editingId ? 'Update' : 'Create')}
                    </Button>
                    {editingId && (
                        <Button type="button" variant="secondary" onClick={resetForm}>
                            Cancel
                        </Button>
                    )}
                </div>
            </Form>
            
            <h4>Existing Grocery Items</h4>
            {loading && <p>Loading...</p>}
            
            <Table striped bordered hover responsive>
                <thead>
                    <tr>
                        <th>Name</th>
                        <th>Brand</th>
                        <th>Category</th>
                        <th>Price</th>
                        <th>Quantity</th>
                        <th>Unit</th>
                        <th>Actions</th>
                    </tr>
                </thead>
                <tbody>
                    {items.map(item => (
                        <tr key={item.id}>
                            <td>{item.name}</td>
                            <td>{item.brand}</td>
                            <td>{item.category}</td>
                            <td>{item.price ? `$${item.price.toFixed(2)}` : 'N/A'}</td>
                            <td>{item.quantity || 'N/A'}</td>
                            <td>{item.unit}</td>
                            <td>
                                <div className="d-flex gap-1">
                                    <Button 
                                        size="sm" 
                                        variant="outline-primary"
                                        onClick={() => handleEdit(item)}
                                    >
                                        Edit
                                    </Button>
                                    <Button 
                                        size="sm" 
                                        variant="outline-danger"
                                        onClick={() => confirmDelete(item.id!)}
                                    >
                                        Delete
                                    </Button>
                                </div>
                            </td>
                        </tr>
                    ))}
                </tbody>
            </Table>
            
            <Modal show={showDeleteModal} onHide={() => setShowDeleteModal(false)}>
                <Modal.Header closeButton>
                    <Modal.Title>Confirm Delete</Modal.Title>
                </Modal.Header>
                <Modal.Body>
                    Are you sure you want to delete this grocery item?
                </Modal.Body>
                <Modal.Footer>
                    <Button variant="secondary" onClick={() => setShowDeleteModal(false)}>
                        Cancel
                    </Button>
                    <Button variant="danger" onClick={handleDelete}>
                        Delete
                    </Button>
                </Modal.Footer>
            </Modal>
        </div>
    );
}
