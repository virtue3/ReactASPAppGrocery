import React, { useState, useEffect } from 'react';
import { Form, Button, Alert, Table, Modal } from 'react-bootstrap';
import { ApiException, BannerItemUpsertDto, GroceryItemModel } from '../api/generated-api';
import { apiClient } from '../api/apiClient';

interface BannerItem extends BannerItemUpsertDto {
    id?: number;
}

export default function BannerGroceryItemForm() {
    const [items, setItems] = useState<BannerItem[]>([]);
    const [groceryItems, setGroceryItems] = useState<GroceryItemModel[]>([]);
    const [selectedGroceryIds, setSelectedGroceryIds] = useState<number[]>([]);
    const [formData, setFormData] = useState<BannerItemUpsertDto>(new BannerItemUpsertDto());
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
            // Note: The API returns void, so we'll need to handle this differently
            // For now, we'll maintain a local state until the API is fixed
            const items = await apiClient.getAllBannerGroceryItems();
            setItems(items);
        } catch (err) {
            setError('Failed to fetch banner items');
        } finally {
            setLoading(false);
        }
    };

    const fetchGroceryItems = async () => {
        try {
            const result = await apiClient.getGroceryItems();
            setGroceryItems(result);
        } catch (err) {
            console.error('Failed to fetch grocery items for selection');
        }
    };

    const handleInputChange = (e: React.ChangeEvent<HTMLInputElement | HTMLTextAreaElement>) => {
        const { name, value } = e.target;
        setFormData(prev => {
            const newData = new BannerItemUpsertDto(prev);
            if (name === 'bannerStartDate' || name === 'bannerEndDate') {
                (newData as any)[name] = value ? new Date(value) : undefined;
            } else {
                (newData as any)[name] = value;
            }
            return newData;
        });
    };

    const handleGroceryItemToggle = (groceryItemId: number) => {
        setSelectedGroceryIds(prev => {
            if (prev.includes(groceryItemId)) {
                return prev.filter(id => id !== groceryItemId);
            } else {
                return [...prev, groceryItemId];
            }
        });
    };

    const handleSubmit = async (e: React.FormEvent) => {
        e.preventDefault();
        setError('');
        setSuccess('');
        
        // Create form data with selected grocery item IDs
        const submitData = new BannerItemUpsertDto(formData);
        (submitData as any).groceryItemIds = selectedGroceryIds;
        
        try {
            setLoading(true);
            
            if (editingId) {
                await apiClient.updateBannerGroceryItem(editingId, submitData);
                setSuccess('Banner item updated successfully');
                // Update local state
                setItems(prev => prev.map(item => {
                    if (item.id === editingId) {
                        const updatedItem = new BannerItemUpsertDto(formData);
                        (updatedItem as any).id = editingId;
                        return updatedItem as BannerItem;
                    }
                    return item;
                }));
            } else {
                try {
                    await apiClient.createBannerGroceryItem(submitData);
                    setSuccess('Banner item created successfully');
                } catch (err) {
                    if(err instanceof ApiException && (err.status < 200 || err.status >= 300)) {
                        setError('Failed to create banner item');
                        return;
                    }
                }
                // Add to local state with a temporary ID
                const newItem = new BannerItemUpsertDto(formData);
                (newItem as any).id = Date.now();
                setItems(prev => [...prev, newItem as BannerItem]);
            }
            
            resetForm();
        } catch (err) {
            setError(editingId ? 'Failed to update banner item' : 'Failed to create banner item');
        } finally {
            setLoading(false);
        }
    };

    const handleEdit = (item: BannerItem) => {
        setFormData(new BannerItemUpsertDto(item));
        setEditingId(item.id || null);
        // Set selected grocery IDs if available
        setSelectedGroceryIds((item as any).groceryItemIds || []);
    };

    const handleDelete = async () => {
        if (!deleteId) return;
        
        try {
            setLoading(true);
            await apiClient.deleteBannerGroceryItem(deleteId);
            setSuccess('Banner item deleted successfully');
            // Remove from local state
            setItems(prev => prev.filter(item => item.id !== deleteId));
        } catch (err) {
            setError('Failed to delete banner item');
        } finally {
            setLoading(false);
            setShowDeleteModal(false);
            setDeleteId(null);
        }
    };

    const resetForm = () => {
        setFormData(new BannerItemUpsertDto());
        setEditingId(null);
        setSelectedGroceryIds([]);
    };

    const confirmDelete = (id: number) => {
        setDeleteId(id);
        setShowDeleteModal(true);
    };

    const formatDateForInput = (date?: Date) => {
        if (!date) return '';
        return date.toISOString().split('T')[0];
    };

    return (
        <div>
            <h3>{editingId ? 'Edit' : 'Create'} Banner Grocery Item</h3>
            
            {error && <Alert variant="danger">{error}</Alert>}
            {success && <Alert variant="success">{success}</Alert>}
            
            <Form onSubmit={handleSubmit} className="mb-4">
                <div className="row">
                    <div className="col-md-6">
                        <Form.Group className="mb-3">
                            <Form.Label>Banner Title *</Form.Label>
                            <Form.Control
                                type="text"
                                name="bannerTitle"
                                value={formData.bannerTitle || ''}
                                onChange={handleInputChange}
                                required
                            />
                        </Form.Group>
                    </div>
                    <div className="col-md-6">
                        <Form.Group className="mb-3">
                            <Form.Label>Banner Image URI</Form.Label>
                            <Form.Control
                                type="url"
                                name="bannerImageUri"
                                value={formData.bannerImageUri || ''}
                                onChange={handleInputChange}
                            />
                        </Form.Group>
                    </div>
                </div>
                
                <Form.Group className="mb-3">
                    <Form.Label>Banner Description</Form.Label>
                    <Form.Control
                        as="textarea"
                        rows={3}
                        name="bannerDescription"
                        value={formData.bannerDescription || ''}
                        onChange={handleInputChange}
                    />
                </Form.Group>
                
                <div className="row">
                    <div className="col-md-6">
                        <Form.Group className="mb-3">
                            <Form.Label>Start Date</Form.Label>
                            <Form.Control
                                type="date"
                                name="bannerStartDate"
                                value={formatDateForInput(formData.bannerStartDate)}
                                onChange={handleInputChange}
                            />
                        </Form.Group>
                    </div>
                    <div className="col-md-6">
                        <Form.Group className="mb-3">
                            <Form.Label>End Date</Form.Label>
                            <Form.Control
                                type="date"
                                name="bannerEndDate"
                                value={formatDateForInput(formData.bannerEndDate)}
                                onChange={handleInputChange}
                            />
                        </Form.Group>
                    </div>
                </div>
                
                <Form.Group className="mb-3">
                    <Form.Label>Select Grocery Items</Form.Label>
                    <div className="border rounded p-3" style={{ maxHeight: '200px', overflowY: 'auto' }}>
                        {groceryItems.length === 0 ? (
                            <p className="text-muted">Loading grocery items...</p>
                        ) : (
                            groceryItems.map(item => (
                                <Form.Check
                                    key={item.id}
                                    type="checkbox"
                                    id={`grocery-${item.id}`}
                                    label={`${item.name} - ${item.brand} (${item.category})`}
                                    checked={selectedGroceryIds.includes(item.id!)}
                                    onChange={() => handleGroceryItemToggle(item.id!)}
                                    className="mb-2"
                                />
                            ))
                        )}
                    </div>
                    <Form.Text className="text-muted">
                        Select grocery items to feature in this banner
                    </Form.Text>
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
            
            <h4>Existing Banner Items</h4>
            {loading && <p>Loading...</p>}
            
            <Table striped bordered hover responsive>
                <thead>
                    <tr>
                        <th>Title</th>
                        <th>Description</th>
                        <th>Start Date</th>
                        <th>End Date</th>
                        <th>Actions</th>
                    </tr>
                </thead>
                <tbody>
                    {items.map(item => (
                        <tr key={item.id}>
                            <td>{item.bannerTitle}</td>
                            <td>{item.bannerDescription}</td>
                            <td>{item.bannerStartDate ? item.bannerStartDate.toLocaleDateString() : 'N/A'}</td>
                            <td>{item.bannerEndDate ? item.bannerEndDate.toLocaleDateString() : 'N/A'}</td>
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
                    Are you sure you want to delete this banner item?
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
