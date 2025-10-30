import { useState } from 'react';
import { Container, Row, Col, Nav } from 'react-bootstrap';
import GroceryItemForm from './components/GroceryItemForm';
import BannerGroceryItemsForm from './components/BannerGroceryItemsForm';
import SaleItemForm from './components/SaleItemForm';

export default function AdminSiteView() {
    const [activeKey, setActiveKey] = useState('grocery-items');

    const renderContent = () => {
        switch (activeKey) {
            case 'banner-grocery-items':
                return <BannerGroceryItemsForm />;
            case 'sale-items':
                return <SaleItemForm />;
            default:
                return <GroceryItemForm />;
        }
    };

    return (
        <Container fluid>
            <div className="d-flex">
                {/* Sidebar */}
                <div className="admin-sidebar" style={{ width: '280px', flexShrink: 0 }}>
                    <div className="p-4">
                        <h4 className="text-light-custom mb-4">
                            🏪 Grocery Admin
                        </h4>
                        <Nav className="flex-column">
                            <Nav.Link
                                className={`nav-link ${activeKey === 'grocery-items' ? 'active' : ''}`}
                                onClick={() => setActiveKey('grocery-items')}
                                style={{ cursor: 'pointer' }}
                            >
                                📦 Grocery Items
                            </Nav.Link>
                            <Nav.Link
                                className={`nav-link ${activeKey === 'banner-grocery-items' ? 'active' : ''}`}
                                onClick={() => setActiveKey('banner-grocery-items')}
                                style={{ cursor: 'pointer' }}
                            >
                                🖼️ Banner Items
                            </Nav.Link>
                            <Nav.Link
                                className={`nav-link ${activeKey === 'sale-items' ? 'active' : ''}`}
                                onClick={() => setActiveKey('sale-items')}
                                style={{ cursor: 'pointer' }}
                            >
                                💰 Sale Items
                            </Nav.Link>
                        </Nav>
                    </div>
                </div>

                {/* Main Content */}
                <div className="admin-content flex-grow-1">
                    <div className="bg-surface shadow-sm border-bottom">
                        <Container fluid className="py-3">
                            <Row>
                                <Col>
                                    <h2 className="mb-0 text-primary-custom">
                                        {activeKey === 'grocery-items' && 'Grocery Items Management'}
                                        {activeKey === 'banner-grocery-items' && 'Banner Items Management'}
                                        {activeKey === 'sale-items' && 'Sale Items Management'}
                                    </h2>
                                    <p className="text-muted-custom mb-0">
                                        {activeKey === 'grocery-items' && 'Manage your store inventory and product catalog'}
                                        {activeKey === 'banner-grocery-items' && 'Configure promotional banners and featured items'}
                                        {activeKey === 'sale-items' && 'Set up sales, discounts, and special offers'}
                                    </p>
                                </Col>
                            </Row>
                        </Container>
                    </div>

                    <Container fluid className="py-4">
                        <Row>
                            <Col>
                                {renderContent()}
                            </Col>
                        </Row>
                    </Container>
                </div>
            </div>
        </Container>
    );
}
