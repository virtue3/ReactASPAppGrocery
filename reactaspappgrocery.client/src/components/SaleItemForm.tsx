import React, { useState, useEffect } from 'react';
import { Form, Button, Alert, Table, Modal } from 'react-bootstrap';
import { SaleItemModel, SaleItemUpsertDto, GroceryItemModel, ApiException } from '../api/generated-api';
import { apiClient } from '../api/apiClient';

export default function SaleItemForm() {
    const [items, setItems] = useState<SaleItemModel[]>([]);
    const [groceryItems, setGroceryItems] = useState<GroceryItemModel[]>([]);
    const [formData, setFormData] = useState<SaleItemUpsertDto>(new SaleItemUpsertDto());
    const [editingId, setEditingId] = useState<number | null>(null);
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState<string>('');
    const [success, setSuccess] = useState<string>('');
    const [showDeleteModal, setShowDeleteModal] = useState(false);
    const [deleteId, setDeleteId] = useState<number | null>(null);

    useEffect(() => {
        fetchItems();
        fetchGroceryItems();
    }, []);

    const fetchItems = async () => {
        try {
            setLoading(true);
            const result = await apiClient.getSaleItems();
            setItems(result);
        } catch (err) {
            setError('Failed to fetch sale items');
        } finally {
            setLoading(false);
        }
    };

    const fetchGroceryItems = async () => {
        try {
            const result = await apiClient.getGroceryItems();
            setGroceryItems(result);
        } catch (err) {
            console.error('Failed to fetch grocery items for dropdown');
        }
    };

    const handleInputChange = (e: React.ChangeEvent<HTMLInputElement | HTMLSelectElement | HTMLTextAreaElement>) => {
        const { name, value } = e.target;
        setFormData(prev => {
            const newData = new SaleItemUpsertDto(prev);
            if (name === 'startDate' || name === 'endDate') {
                (newData as any)[name] = value ? new Date(value) : undefined;
            } else if (name === 'groceryItemId' || name === 'discountPercentage') {
                (newData as any)[name] = value === '' ? undefined : Number(value);
            } else {
                (newData as any)[name] = value;
            }
            return newData;
        });
    };

    const handleSubmit = async (e: React.FormEvent) => {
        e.preventDefault();
        setError('');
        setSuccess('');
        
        try {
            setLoading(true);
            
            if (editingId) {
                await apiClient.updateSaleItem(editingId, formData);
                setSuccess('Sale item updated successfully');
            } else {
                try { 
                    await apiClient.createSaleItem(formData);
                    setSuccess('Sale item created successfully');
                } catch (err) {
                    if(err instanceof ApiException && (err.status < 200 || err.status >= 300)) {
                        setError('Failed to create sale item');
                        return;
                    }
                }
            }
            
            resetForm();
            await fetchItems();
        } catch (err) {
            setError(editingId ? 'Failed to update sale item' : 'Failed to create sale item');
        } finally {
            setLoading(false);
        }
    };

    const handleEdit = (item: SaleItemModel) => {
        const editData = new SaleItemUpsertDto({
            groceryItemId: item.groceryItemId,
            discountPercentage: item.discountPercentage,
            startDate: item.startDate,
            endDate: item.endDate,
            saleDescription: item.saleDescription
        });
        setFormData(editData);
        setEditingId(item.id || null);
    };

    const handleDelete = async () => {
        if (!deleteId) return;
        
        try {
            setLoading(true);
            await apiClient.deleteSaleItem(deleteId);
            setSuccess('Sale item deleted successfully');
            await fetchItems();
        } catch (err) {
            setError('Failed to delete sale item');
        } finally {
            setLoading(false);
            setShowDeleteModal(false);
            setDeleteId(null);
        }
    };

    const resetForm = () => {
        setFormData(new SaleItemUpsertDto());
        setEditingId(null);
    };

    const confirmDelete = (id: number) => {
        setDeleteId(id);
        setShowDeleteModal(true);
    };

    const formatDateForInput = (date?: Date) => {
        if (!date) return '';
        return date.toISOString().split('T')[0];
    };

    const getGroceryItemName = (groceryItemId?: number) => {
        const item = groceryItems.find(gi => gi.id === groceryItemId);
        return item ? `${item.name} (${item.brand})` : 'Unknown Item';
    };

    return (
        <div>
            <h3>{editingId ? 'Edit' : 'Create'} Sale Item</h3>
            
            {error && <Alert variant="danger">{error}</Alert>}
            {success && <Alert variant="success">{success}</Alert>}
            
            <Form onSubmit={handleSubmit} className="mb-4">
                <div className="row">
                    <div className="col-md-6">
                        <Form.Group className="mb-3">
                            <Form.Label>Grocery Item *</Form.Label>
                            <Form.Select
                                name="groceryItemId"
                                value={formData.groceryItemId || ''}
                                onChange={handleInputChange}
                                required
                            >
                                <option value="">Select a grocery item...</option>
                                {groceryItems.map(item => (
                                    <option key={item.id} value={item.id}>
                                        {item.name} - {item.brand} ({item.category})
                                    </option>
                                ))}
                            </Form.Select>
                        </Form.Group>
                    </div>
                    <div className="col-md-6">
                        <Form.Group className="mb-3">
                            <Form.Label>Discount Percentage *</Form.Label>
                            <Form.Control
                                type="number"
                                step="0.01"
                                min="0"
                                max="100"
                                name="discountPercentage"
                                value={formData.discountPercentage || ''}
                                onChange={handleInputChange}
                                required
                            />
                        </Form.Group>
                    </div>
                </div>
                
                <div className="row">
                    <div className="col-md-6">
                        <Form.Group className="mb-3">
                            <Form.Label>Start Date *</Form.Label>
                            <Form.Control
                                type="date"
                                name="startDate"
                                value={formatDateForInput(formData.startDate)}
                                onChange={handleInputChange}
                                required
                            />
                        </Form.Group>
                    </div>
                    <div className="col-md-6">
                        <Form.Group className="mb-3">
                            <Form.Label>End Date *</Form.Label>
                            <Form.Control
                                type="date"
                                name="endDate"
                                value={formatDateForInput(formData.endDate)}
                                onChange={handleInputChange}
                                required
                            />
                        </Form.Group>
                    </div>
                </div>
                
                <Form.Group className="mb-3">
                    <Form.Label>Sale Description</Form.Label>
                    <Form.Control
                        as="textarea"
                        rows={3}
                        name="saleDescription"
                        value={formData.saleDescription || ''}
                        onChange={handleInputChange}
                        placeholder="Optional description for the sale..."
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
            
            <h4>Existing Sale Items</h4>
            {loading && <p>Loading...</p>}
            
            <Table striped bordered hover responsive>
                <thead>
                    <tr>
                        <th>Grocery Item</th>
                        <th>Discount %</th>
                        <th>Start Date</th>
                        <th>End Date</th>
                        <th>Status</th>
                        <th>Description</th>
                        <th>Actions</th>
                    </tr>
                </thead>
                <tbody>
                    {items.map(item => (
                        <tr key={item.id}>
                            <td>{getGroceryItemName(item.groceryItemId)}</td>
                            <td>{item.discountPercentage}%</td>
                            <td>{item.startDate ? item.startDate.toLocaleDateString() : 'N/A'}</td>
                            <td>{item.endDate ? item.endDate.toLocaleDateString() : 'N/A'}</td>
                            <td>
                                <span className={`badge ${item.isActive ? 'bg-success' : 'bg-secondary'}`}>
                                    {item.isActive ? 'Active' : 'Inactive'}
                                </span>
                            </td>
                            <td>{item.saleDescription || 'N/A'}</td>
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
                    Are you sure you want to delete this sale item?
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
