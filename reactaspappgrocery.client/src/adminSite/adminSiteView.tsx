import React, { useState } from 'react';
import { Container, Nav, Tab } from 'react-bootstrap';
import GroceryItemForm from '../components/GroceryItemForm';
import BannerGroceryItemForm from '../components/BannerGroceryItemForm';
import SaleItemForm from '../components/SaleItemForm';

export default function AdminSiteView() {
    const [activeKey, setActiveKey] = useState('grocery-items');

    return (
        <Container>
            <h1 className="mb-4">Admin Dashboard</h1>
            
            <Tab.Container id="admin-tabs" activeKey={activeKey} onSelect={(k) => setActiveKey(k || 'grocery-items')}>
                <Nav variant="tabs" className="mb-3 text-decoration-none text-primary">
                    <Nav.Item  >
                        <Nav.Link eventKey="grocery-items" className="text-decoration-none text-primary">Grocery Items</Nav.Link>
                    </Nav.Item>
                    <Nav.Item>
                        <Nav.Link eventKey="banner-grocery-items" className="text-decoration-none text-primary">Banner Grocery Items</Nav.Link>
                    </Nav.Item>
                    <Nav.Item>
                        <Nav.Link eventKey="sale-items" className="text-decoration-none text-primary">Sale Items</Nav.Link>
                    </Nav.Item>
                </Nav>
                
                <Tab.Content>
                    <Tab.Pane eventKey="grocery-items">
                        <div className="p-3">
                            <GroceryItemForm />
                        </div>
                    </Tab.Pane>
                    
                    <Tab.Pane eventKey="banner-grocery-items">
                        <div className="p-3">
                            <BannerGroceryItemForm />
                        </div>
                    </Tab.Pane>
                    
                    <Tab.Pane eventKey="sale-items">
                        <div className="p-3">
                            <SaleItemForm />
                        </div>
                    </Tab.Pane>
                </Tab.Content>
            </Tab.Container>
        </Container>
    );
}
